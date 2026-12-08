using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LearnAI.Kernel.Services
{
    public class MemoryRecord
    {
        [VectorStoreKey]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [VectorStoreData]
        public string Content { get; set; } = string.Empty;

        [VectorStoreData]
        public string Description { get; set; } = string.Empty;

        [VectorStoreData]
        public string OwnerId { get; set; } = string.Empty;

        [VectorStoreVector(dimensions: 1536)]
        public ReadOnlyMemory<float> Vector { get; set; }
    }

    public class KernelMemoryService
    {
        private readonly VectorStoreCollection<string, MemoryRecord> _collection;
        private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingService;

        public KernelMemoryService(VectorStore vectorStore, IEmbeddingGenerator<string, Embedding<float>> embeddingService)
        {
            _embeddingService = embeddingService;
            _collection = vectorStore.GetCollection<string, MemoryRecord>("semantic_memory");
        }

        public async Task<MemoryRecord> SaveMemoryAsync(string content, string description, string ownerId, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(content);
            ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);
            await _collection.EnsureCollectionExistsAsync(cancellationToken);

            var embedding = await _embeddingService.GenerateVectorAsync(content, cancellationToken: cancellationToken);

            var record = new MemoryRecord
            {
                Content = content,
                Description = description,
                OwnerId = ownerId,
                Vector = embedding
            };

            await _collection.UpsertAsync(record, cancellationToken);
            return record;
        }

        public async Task<List<MemoryRecord>> SearchMemoryAsync(string query, string ownerId, int maxResults = 3, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(query);
            ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxResults);
            await _collection.EnsureCollectionExistsAsync(cancellationToken);

            var results = new List<MemoryRecord>();
            var queryVector = await _embeddingService.GenerateVectorAsync(query, cancellationToken: cancellationToken);
            var options = new VectorSearchOptions<MemoryRecord>
            {
                Filter = record => record.OwnerId == ownerId,
                IncludeVectors = false
            };

            var searchResult = _collection.SearchAsync(queryVector, top: maxResults, options, cancellationToken);
            await foreach (var item in searchResult.WithCancellation(cancellationToken))
            {
                results.Add(item.Record);
            }

            return results;
        }

        public async Task<bool> UpdateMemoryAsync(string id, string content, string description, string ownerId, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            ArgumentException.ThrowIfNullOrWhiteSpace(content);
            ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);
            await _collection.EnsureCollectionExistsAsync(cancellationToken);

            var record = await _collection.GetAsync(id, cancellationToken: cancellationToken);
            if (record is null || !string.Equals(record.OwnerId, ownerId, StringComparison.Ordinal))
            {
                return false;
            }

            record.Content = content;
            record.Description = description;
            record.Vector = await _embeddingService.GenerateVectorAsync(content, cancellationToken: cancellationToken);
            await _collection.UpsertAsync(record, cancellationToken);
            return true;
        }

        public async Task<bool> DeleteMemoryAsync(string id, string ownerId, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);
            await _collection.EnsureCollectionExistsAsync(cancellationToken);

            var record = await _collection.GetAsync(id, cancellationToken: cancellationToken);
            if (record is null || !string.Equals(record.OwnerId, ownerId, StringComparison.Ordinal))
            {
                return false;
            }

            await _collection.DeleteAsync(id, cancellationToken);
            return true;
        }
    }
}