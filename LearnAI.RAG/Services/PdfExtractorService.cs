using System;
using System.IO;
using System.Text;
using System.Threading;
using UglyToad.PdfPig;

namespace LearnAI.RAG.Services
{
    public class PdfExtractorService
    {
        public string ExtractTextFromStream(Stream pdfStream, int maxPages, int maxCharacters, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(pdfStream);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPages);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxCharacters);
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                using var document = PdfDocument.Open(pdfStream);
                if (document.NumberOfPages > maxPages)
                {
                    throw new PdfExtractionLimitExceededException($"PDF exceeds the configured limit of {maxPages} pages.");
                }

                var contentBuilder = new StringBuilder();
                for (int pageNumber = 1; pageNumber <= document.NumberOfPages; pageNumber++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var page = document.GetPage(pageNumber);
                    bool pageHasText = false;

                    foreach (var word in page.GetWords())
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        int separatorLength = pageHasText ? 1 : contentBuilder.Length == 0 ? 0 : Environment.NewLine.Length;
                        if ((long)contentBuilder.Length + separatorLength + word.Text.Length > maxCharacters)
                        {
                            throw new PdfExtractionLimitExceededException($"Extracted PDF text exceeds the configured limit of {maxCharacters} characters.");
                        }

                        if (pageHasText)
                        {
                            contentBuilder.Append(' ');
                        }
                        else if (contentBuilder.Length > 0)
                        {
                            contentBuilder.AppendLine();
                        }

                        contentBuilder.Append(word.Text);
                        pageHasText = true;
                    }
                }

                return contentBuilder.ToString();
            }
            catch (PdfExtractionLimitExceededException)
            {
                throw;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("The uploaded file is not a valid or supported PDF.", ex);
            }
        }
    }
}
