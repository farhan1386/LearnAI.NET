using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using LearnAI.Kernel.Services;
using CommunityToolkit.VectorData.InMemory;

namespace LearnAI.AITests.KernelServices
{
    public class KernelMemoryService_Tests
    {
        private readonly VectorStore _vectorStore;
        private readonly Mock<IEmbeddingGenerator<string, Embedding<float>>> _mockEmbeddingService;
        private readonly KernelMemoryService _memoryService;

        public KernelMemoryService_Tests()
        {
            _vectorStore = new InMemoryVectorStore();
            _mockEmbeddingService = new Mock<IEmbeddingGenerator<string, Embedding<float>>>();
            _memoryService = new KernelMemoryService(_vectorStore, _mockEmbeddingService.Object);
        }

        [Fact]
        public async Task SaveMemoryAsync_ValidInput_PersistsRecordToStore()
        {
            var content = "Semantic Kernel orchestrates AI workflows.";
            var description = "Core concept definition.";
            var ownerId = Guid.NewGuid().ToString("D");
            var mockVector = new float[] { 0.5f };
            var expectedEmbedding = new ReadOnlyMemory<float>(mockVector);

            _mockEmbeddingService
                .Setup(s => s.GenerateAsync(
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<EmbeddingGenerationOptions?>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GeneratedEmbeddings<Embedding<float>>(
                    new List<Embedding<float>> { new Embedding<float>(expectedEmbedding) }));

            var collection = _vectorStore.GetCollection<string, MemoryRecord>("semantic_memory");
            await collection.EnsureCollectionExistsAsync();

            await _memoryService.SaveMemoryAsync(content, description, ownerId);

            var searchOptions = new VectorSearchOptions<MemoryRecord>();
            var results = collection.SearchAsync(expectedEmbedding, top: 1, searchOptions);

            var items = new List<VectorSearchResult<MemoryRecord>>();
            await foreach (var item in results)
            {
                items.Add(item);
            }

            Assert.Single(items);
            Assert.Equal(content, items[0].Record.Content);
            Assert.Equal(description, items[0].Record.Description);
            Assert.Equal(ownerId, items[0].Record.OwnerId);
        }

        [Fact]
        public async Task SearchMemoryAsync_ValidQuery_ReturnsMatchingRecords()
        {
            var query = "workflows";
            var content = "Semantic Kernel orchestrates AI workflows.";
            var description = "Core concept definition.";
            var ownerId = Guid.NewGuid().ToString("D");
            var mockVector = new float[] { 0.5f };
            var expectedEmbedding = new ReadOnlyMemory<float>(mockVector);

            _mockEmbeddingService
                .Setup(s => s.GenerateAsync(
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<EmbeddingGenerationOptions?>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GeneratedEmbeddings<Embedding<float>>(
                    new List<Embedding<float>> { new Embedding<float>(expectedEmbedding) }));

            var collection = _vectorStore.GetCollection<string, MemoryRecord>("semantic_memory");
            await collection.EnsureCollectionExistsAsync();

            await collection.UpsertAsync(new MemoryRecord
            {
                Content = content,
                Description = description,
                OwnerId = ownerId,
                Vector = expectedEmbedding
            });

            var searchResults = await _memoryService.SearchMemoryAsync(query, ownerId, maxResults: 1);

            Assert.Single(searchResults);
            Assert.Equal(content, searchResults[0].Content);
            Assert.Equal(description, searchResults[0].Description);
            Assert.Equal(ownerId, searchResults[0].OwnerId);
        }

        [Fact]
        public async Task MemoryOperations_AreRestrictedToTheOwningUser()
        {
            var ownerId = Guid.NewGuid().ToString("D");
            var otherOwnerId = Guid.NewGuid().ToString("D");
            var embedding = new ReadOnlyMemory<float>(new float[] { 0.5f });
            _mockEmbeddingService
                .Setup(s => s.GenerateAsync(
                    It.IsAny<IEnumerable<string>>(),
                    It.IsAny<EmbeddingGenerationOptions?>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GeneratedEmbeddings<Embedding<float>>(
                    new List<Embedding<float>> { new Embedding<float>(embedding) }));

            var ownedRecord = await _memoryService.SaveMemoryAsync("Private user memory", "private", ownerId);
            await _memoryService.SaveMemoryAsync("Other user's memory", "private", otherOwnerId);

            var ownerResults = await _memoryService.SearchMemoryAsync("private memory", ownerId);
            var otherResults = await _memoryService.SearchMemoryAsync("private memory", otherOwnerId);

            Assert.Single(ownerResults);
            Assert.Equal(ownedRecord.Id, ownerResults[0].Id);
            Assert.Single(otherResults);
            Assert.NotEqual(ownedRecord.Id, otherResults[0].Id);
            Assert.False(await _memoryService.UpdateMemoryAsync(ownedRecord.Id, "stolen", "", otherOwnerId));
            Assert.False(await _memoryService.DeleteMemoryAsync(ownedRecord.Id, otherOwnerId));

            var unchangedResults = await _memoryService.SearchMemoryAsync("private memory", ownerId);
            Assert.Equal("Private user memory", Assert.Single(unchangedResults).Content);

            Assert.True(await _memoryService.UpdateMemoryAsync(ownedRecord.Id, "Updated private memory", "updated", ownerId));
            Assert.Equal("Updated private memory", Assert.Single(await _memoryService.SearchMemoryAsync("updated", ownerId)).Content);
            Assert.True(await _memoryService.DeleteMemoryAsync(ownedRecord.Id, ownerId));
            Assert.Empty(await _memoryService.SearchMemoryAsync("updated", ownerId));
        }
    }
}