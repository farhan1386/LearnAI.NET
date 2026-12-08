using System;
using System.Collections.Generic;
using System.Text;

namespace LearnAI.Chat.Models
{
    public class WebChatSendDto
    {
        public string? Message { get; set; }
        public string? UserMessage { get; set; }
        public string? Model { get; set; }
        public string? SelectedModel { get; set; }
        public string? SystemPrompt { get; set; }
        public string? SessionId { get; set; }
        public float Temperature { get; set; } = 0.7f;
        public int MaxTokens { get; set; } = 1000;
    }
}
