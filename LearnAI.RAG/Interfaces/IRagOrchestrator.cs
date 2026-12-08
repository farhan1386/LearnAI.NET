using System;
using System.Collections.Generic;
using System.Text;

namespace LearnAI.RAG.Interfaces
{
    public interface IRagOrchestrator
    {
        Task IngestDocumentAsync(string content, string documentName, string userId, CancellationToken cancellationToken = default);
        Task<string> QueryAsync(string userPrompt, string userId, CancellationToken cancellationToken = default);
    }
}
