namespace LearnAI.API.Options
{
    public sealed class RagUploadOptions
    {
        public long MaxUploadBytes { get; set; }
        public long MaxRequestBodyBytes { get; set; }
        public int MaxPdfPages { get; set; }
        public int MaxExtractedTextCharacters { get; set; }
        public int PermitLimit { get; set; }
        public int WindowSeconds { get; set; }
        public int QueueLimit { get; set; }

        public bool IsValid() =>
            MaxUploadBytes > 0 &&
            MaxRequestBodyBytes > MaxUploadBytes &&
            MaxPdfPages > 0 &&
            MaxExtractedTextCharacters > 0 &&
            PermitLimit > 0 &&
            WindowSeconds > 0 &&
            QueueLimit >= 0;
    }
}
