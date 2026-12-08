using LearnAI.API.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace LearnAI.AITests.KernelServices
{
    public class KernelMemoryController_Tests
    {
        [Fact]
        public async Task MemoryEndpoints_RejectMissingOrInvalidOwnerIdentity()
        {
            var controller = new KernelController(null!, null!, null!, null!);

            var save = await controller.SaveMemory(
                new KernelMemorySaveRequest { Content = "private" },
                ownerId: null,
                CancellationToken.None);
            var search = await controller.SearchMemory("private", ownerId: "not-a-guid");
            var update = await controller.UpdateMemory(
                new KernelMemoryUpdateRequest { Id = "memory-id", Content = "updated" },
                ownerId: Guid.Empty.ToString("D"),
                CancellationToken.None);
            var delete = await controller.DeleteMemory(
                new KernelMemoryDeleteRequest { Id = "memory-id" },
                ownerId: "not-a-guid",
                CancellationToken.None);

            Assert.IsType<UnauthorizedObjectResult>(save);
            Assert.IsType<UnauthorizedObjectResult>(search);
            Assert.IsType<UnauthorizedObjectResult>(update);
            Assert.IsType<UnauthorizedObjectResult>(delete);
        }
    }
}
