namespace LearnAI.RAG.Services
{
    public sealed class PdfExtractionLimitExceededException : Exception
    {
        public PdfExtractionLimitExceededException(string message) : base(message)
        {
        }
    }
}
