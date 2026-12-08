using LearnAI.RAG.Services;
using System;
using System.IO;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;
using Xunit;

namespace LearnAI.AITests.RAGServices
{
    public class PdfExtractorService_Tests
    {
        private readonly PdfExtractorService _extractorService;

        public PdfExtractorService_Tests()
        {
            _extractorService = new PdfExtractorService();
        }

        [Fact]
        public void ExtractTextFromStream_NullStream_ThrowsArgumentNullException()
        {
            // Act   // Assert
            Assert.Throws<ArgumentNullException>(() => _extractorService.ExtractTextFromStream(null!, maxPages: 1, maxCharacters: 100));
        }

        [Fact]
        public void ExtractTextFromStream_ValidPdfStream_ReturnsExtractedText()
        {
            // Arrange
            var expectedText = "Hello from PDF page content!";
            using var pdfStream = new MemoryStream();

            var builder = new PdfDocumentBuilder();
            var page = builder.AddPage(PageSize.A4);

            var font = builder.AddStandard14Font(Standard14Font.Helvetica);

            // Fix: Use AddText and wrap coordinates in a PdfPoint struct
            page.AddText(expectedText, 12, new PdfPoint(10, 500), font);

            var bytes = builder.Build();
            pdfStream.Write(bytes, 0, bytes.Length);
            pdfStream.Position = 0;

            // Act
            var result = _extractorService.ExtractTextFromStream(pdfStream, maxPages: 1, maxCharacters: 1000);

            // Assert
            Assert.Contains(expectedText, result);
        }

        [Fact]
        public void ExtractTextFromStream_ExcessPages_ThrowsLimitException()
        {
            using var pdfStream = CreatePdf("Page one", "Page two");

            Assert.Throws<PdfExtractionLimitExceededException>(() =>
                _extractorService.ExtractTextFromStream(pdfStream, maxPages: 1, maxCharacters: 1000));
        }

        [Fact]
        public void ExtractTextFromStream_ExcessText_ThrowsLimitException()
        {
            using var pdfStream = CreatePdf("This page has more text than the configured maximum.");

            Assert.Throws<PdfExtractionLimitExceededException>(() =>
                _extractorService.ExtractTextFromStream(pdfStream, maxPages: 1, maxCharacters: 5));
        }

        [Fact]
        public void ExtractTextFromStream_InvalidPdf_ThrowsInvalidDataException()
        {
            using var invalidPdf = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("not a pdf"));

            Assert.Throws<InvalidDataException>(() =>
                _extractorService.ExtractTextFromStream(invalidPdf, maxPages: 1, maxCharacters: 100));
        }

        [Fact]
        public void ExtractTextFromStream_PreCancelled_ThrowsOperationCanceledException()
        {
            using var pdfStream = CreatePdf("Cancellation check");
            using var cancellationSource = new System.Threading.CancellationTokenSource();
            cancellationSource.Cancel();

            Assert.Throws<OperationCanceledException>(() =>
                _extractorService.ExtractTextFromStream(pdfStream, maxPages: 1, maxCharacters: 1000, cancellationSource.Token));
        }

        private static MemoryStream CreatePdf(params string[] pageTexts)
        {
            var builder = new PdfDocumentBuilder();
            var font = builder.AddStandard14Font(Standard14Font.Helvetica);
            foreach (var pageText in pageTexts)
            {
                var page = builder.AddPage(PageSize.A4);
                page.AddText(pageText, 12, new PdfPoint(10, 500), font);
            }

            return new MemoryStream(builder.Build());
        }
    }
}