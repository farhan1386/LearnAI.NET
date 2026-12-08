using LearnAI.API.Controllers;
using LearnAI.API.Options;
using LearnAI.RAG.Interfaces;
using LearnAI.RAG.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using System.Reflection;
using System.Text;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;

namespace LearnAI.AITests.RAGServices
{
    public class RagController_Tests
    {
        private static readonly string UserId = Guid.NewGuid().ToString("D");

        [Fact]
        public async Task UploadPdf_FileLargerThanConfiguredLimit_Returns413WithoutProcessing()
        {
            var pdf = CreatePdf("valid pdf");
            var orchestrator = new Mock<IRagOrchestrator>();
            var controller = CreateController(orchestrator, new RagUploadOptions
            {
                MaxUploadBytes = pdf.Length - 1,
                MaxRequestBodyBytes = pdf.Length + 1024,
                MaxPdfPages = 2,
                MaxExtractedTextCharacters = 1000,
                PermitLimit = 5,
                WindowSeconds = 60,
                QueueLimit = 0
            });

            var result = await controller.UploadPdf(CreateFormFile(pdf), UserId, CancellationToken.None);

            Assert.Equal(StatusCodes.Status413PayloadTooLarge, Assert.IsType<ObjectResult>(result).StatusCode);
            orchestrator.Verify(service => service.IngestDocumentAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UploadPdf_ExcessPages_Returns413WithoutProcessing()
        {
            var pdf = CreatePdf("First page", "Second page");
            var orchestrator = new Mock<IRagOrchestrator>();
            var controller = CreateController(orchestrator, CreateLimits(maxPdfPages: 1));

            var result = await controller.UploadPdf(CreateFormFile(pdf), UserId, CancellationToken.None);

            Assert.Equal(StatusCodes.Status413PayloadTooLarge, Assert.IsType<ObjectResult>(result).StatusCode);
            orchestrator.Verify(service => service.IngestDocumentAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UploadPdf_ExtractedTextExceedsLimit_Returns413WithoutProcessing()
        {
            var pdf = CreatePdf("This extracted page text is longer than the configured limit.");
            var orchestrator = new Mock<IRagOrchestrator>();
            var controller = CreateController(orchestrator, CreateLimits(maxExtractedTextCharacters: 5));

            var result = await controller.UploadPdf(CreateFormFile(pdf), UserId, CancellationToken.None);

            Assert.Equal(StatusCodes.Status413PayloadTooLarge, Assert.IsType<ObjectResult>(result).StatusCode);
            orchestrator.Verify(service => service.IngestDocumentAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UploadPdf_InvalidPdf_Returns400WithoutProcessing()
        {
            var invalidPdf = Encoding.UTF8.GetBytes("not a pdf document");
            var orchestrator = new Mock<IRagOrchestrator>();
            var controller = CreateController(orchestrator, CreateLimits());

            var result = await controller.UploadPdf(CreateFormFile(invalidPdf), UserId, CancellationToken.None);

            Assert.Equal(StatusCodes.Status400BadRequest, Assert.IsType<BadRequestObjectResult>(result).StatusCode);
            orchestrator.Verify(service => service.IngestDocumentAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UploadPdf_CancelledRequest_StopsBeforeIngestion()
        {
            var pdf = CreatePdf("Cancellation test");
            var orchestrator = new Mock<IRagOrchestrator>();
            var controller = CreateController(orchestrator, CreateLimits());
            using var cancellationSource = new CancellationTokenSource();
            cancellationSource.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                controller.UploadPdf(CreateFormFile(pdf), UserId, cancellationSource.Token));
            orchestrator.Verify(service => service.IngestDocumentAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UploadPdf_ValidPdf_PassesExtractedTextAndCancellationToRagPipeline()
        {
            var pdf = CreatePdf("Valid extracted content");
            var orchestrator = new Mock<IRagOrchestrator>();
            orchestrator.Setup(service => service.IngestDocumentAsync(
                    "Valid extracted content", "upload.pdf", UserId, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            var controller = CreateController(orchestrator, CreateLimits());

            var result = await controller.UploadPdf(CreateFormFile(pdf), UserId, CancellationToken.None);

            Assert.IsType<OkObjectResult>(result);
            orchestrator.Verify(service => service.IngestDocumentAsync(
                "Valid extracted content", "upload.pdf", UserId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public void ExpensiveRagEndpoints_AreRateLimited()
        {
            var uploadAttribute = typeof(RagController).GetMethod(nameof(RagController.UploadPdf))!
                .GetCustomAttribute<EnableRateLimitingAttribute>();
            var queryAttribute = typeof(RagController).GetMethod(nameof(RagController.QueryDocument))!
                .GetCustomAttribute<EnableRateLimitingAttribute>();

            Assert.Equal("RagProcessing", uploadAttribute?.PolicyName);
            Assert.Equal("RagProcessing", queryAttribute?.PolicyName);
        }

        private static RagController CreateController(Mock<IRagOrchestrator> orchestrator, RagUploadOptions limits) =>
            new(new PdfExtractorService(), orchestrator.Object, Options.Create(limits), NullLogger<RagController>.Instance);

        private static RagUploadOptions CreateLimits(int maxPdfPages = 5, int maxExtractedTextCharacters = 1000) => new()
        {
            MaxUploadBytes = 1_000_000,
            MaxRequestBodyBytes = 1_100_000,
            MaxPdfPages = maxPdfPages,
            MaxExtractedTextCharacters = maxExtractedTextCharacters,
            PermitLimit = 5,
            WindowSeconds = 60,
            QueueLimit = 0
        };

        private static FormFile CreateFormFile(byte[] bytes) =>
            new(new MemoryStream(bytes), 0, bytes.Length, "file", "upload.pdf");

        private static byte[] CreatePdf(params string[] pageTexts)
        {
            var builder = new PdfDocumentBuilder();
            var font = builder.AddStandard14Font(Standard14Font.Helvetica);
            foreach (var text in pageTexts)
            {
                var page = builder.AddPage(PageSize.A4);
                page.AddText(text, 12, new PdfPoint(10, 500), font);
            }

            return builder.Build();
        }
    }
}
