using LearnAI.Chat.Models;

namespace LearnAI.Chat.Services
{
    public class TokenService
    {
        public int EstimateTokens(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            return (int)Math.Ceiling(text.Length / 4.0);
        }

        public TokenAnalysis Analyze(string? text)
        {
            string safeText = text ?? string.Empty;
            int words = string.IsNullOrWhiteSpace(safeText)
                ? 0
                : safeText.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

            return new TokenAnalysis
            {
                Text = safeText,
                TokenCount = EstimateTokens(safeText),
                CharacterCount = safeText.Length,
                WordCount = words
            };
        }
    }
}
