using LearnAI.API.Options;
using LearnAI.RAG.Interfaces;
using LearnAI.RAG.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System.IO;

namespace LearnAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RagController : ControllerBase
    {
        private readonly PdfExtractorService _pdfExtractor;
        private readonly IRagOrchestrator _ragOrchestrator;
        private readonly RagUploadOptions _uploadOptions;
        private readonly ILogger<RagController> _logger;

        public RagController(
            PdfExtractorService pdfExtractor,
            IRagOrchestrator ragOrchestrator,
            IOptions<RagUploadOptions> uploadOptions,
            ILogger<RagController> logger)
        {
            _pdfExtractor = pdfExtractor ?? throw new ArgumentNullException(nameof(pdfExtractor));
            _ragOrchestrator = ragOrchestrator ?? throw new ArgumentNullException(nameof(ragOrchestrator));
            _uploadOptions = uploadOptions?.Value ?? throw new ArgumentNullException(nameof(uploadOptions));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpPost("upload")]
        [EnableRateLimiting("RagProcessing")]
        public async Task<IActionResult> UploadPdf([FromForm] IFormFile? file, [FromQuery] string userId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest(new { Error = "An authenticated user ID is required." });
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { Error = "A non-empty PDF file is required." });
            }

            if (file.Length > _uploadOptions.MaxUploadBytes)
            {
                return StatusCode(StatusCodes.Status413PayloadTooLarge, new { Error = "PDF file exceeds the configured upload size limit." });
            }

            if (!file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { Error = "Only PDF documents are supported." });
            }

            try
            {
                await using var stream = file.OpenReadStream();
                string extractedText = await Task.Run(
                    () => _pdfExtractor.ExtractTextFromStream(stream, _uploadOptions.MaxPdfPages, _uploadOptions.MaxExtractedTextCharacters, cancellationToken),
                    cancellationToken);
                await _ragOrchestrator.IngestDocumentAsync(extractedText, Path.GetFileName(file.FileName), userId, cancellationToken);

                return Ok(new { Message = "PDF successfully processed and indexed." });
            }
            catch (PdfExtractionLimitExceededException ex)
            {
                return StatusCode(StatusCodes.Status413PayloadTooLarge, new { Error = ex.Message });
            }
            catch (InvalidDataException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PDF processing failed for user {UserId}.", userId);
                return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "PDF processing failed.");
            }
        }

        [HttpGet("query")]
        [EnableRateLimiting("RagProcessing")]
        public async Task<IActionResult> QueryDocument([FromQuery] string prompt, [FromQuery] string userId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest(new { Error = "An authenticated user ID is required." });
            }

            if (string.IsNullOrWhiteSpace(prompt))
            {
                return BadRequest(new { Error = "The query prompt cannot be empty." });
            }

            try
            {
                string executionResponse = await _ragOrchestrator.QueryAsync(prompt, userId, cancellationToken);
                return Ok(new { Response = executionResponse });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RAG query failed for user {UserId}.", userId);
                return Problem(statusCode: StatusCodes.Status500InternalServerError, title: "RAG query failed.");
            }
        }
    }
}