using LearnAI.Kernel.Services;
using Microsoft.AspNetCore.Mvc;

namespace LearnAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KernelController : ControllerBase
    {
        private readonly MultiStepPlanner _planner;
        private readonly StepWiseWorkflowHandler _workflowHandler;
        private readonly KernelMemoryService _memoryService;
        private readonly Microsoft.SemanticKernel.Kernel _kernel;

        public KernelController(
            MultiStepPlanner planner,
            StepWiseWorkflowHandler workflowHandler,
            KernelMemoryService memoryService,
            Microsoft.SemanticKernel.Kernel kernel)
        {
            _planner = planner;
            _workflowHandler = workflowHandler;
            _memoryService = memoryService;
            _kernel = kernel;
        }

        [HttpPost("plan")]
        public async Task<IActionResult> ExecutePlan([FromBody] KernelGoalRequest? request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Goal))
            {
                return BadRequest(new { Error = "Goal is required." });
            }

            try
            {
                string result = await _planner.ExecutePlanAsync(request.Goal);
                return Ok(new { Output = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Kernel plan execution failed: {ex.Message}" });
            }
        }

        [HttpPost("workflow")]
        public async Task<IActionResult> RunWorkflow([FromBody] KernelWorkflowRequest? request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Input))
            {
                return BadRequest(new { Error = "Workflow input is required." });
            }

            try
            {
                string initialState = string.IsNullOrWhiteSpace(request.InitialState)
                    ? "Start"
                    : request.InitialState;

                string result = await _workflowHandler.RunWorkflowAsync(request.Input, initialState);
                return Ok(new { Output = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Workflow execution failed: {ex.Message}" });
            }
        }

        [HttpPost("memory")]
        public async Task<IActionResult> SaveMemory(
            [FromBody] KernelMemorySaveRequest? request,
            [FromQuery] string? ownerId,
            CancellationToken cancellationToken)
        {
            if (!TryNormalizeOwnerId(ownerId, out var validatedOwnerId))
            {
                return Unauthorized(new { Error = "A valid authenticated user identity is required." });
            }

            if (request == null || string.IsNullOrWhiteSpace(request.Content))
            {
                return BadRequest(new { Error = "Memory content is required." });
            }

            try
            {
                await _memoryService.SaveMemoryAsync(request.Content, request.Description ?? string.Empty, validatedOwnerId, cancellationToken);
                return Ok(new { Message = "Memory saved to semantic vector store." });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Failed to save memory: {ex.Message}" });
            }
        }

        [HttpGet("memory/search")]
        public async Task<IActionResult> SearchMemory(
            [FromQuery] string query,
            [FromQuery] string? ownerId,
            [FromQuery] int maxResults = 3,
            CancellationToken cancellationToken = default)
        {
            if (!TryNormalizeOwnerId(ownerId, out var validatedOwnerId))
            {
                return Unauthorized(new { Error = "A valid authenticated user identity is required." });
            }

            if (string.IsNullOrWhiteSpace(query) || maxResults <= 0)
            {
                return BadRequest(new { Error = "A query and positive maxResults value are required." });
            }

            try
            {
                var records = await _memoryService.SearchMemoryAsync(query, validatedOwnerId, maxResults, cancellationToken);
                return Ok(records.Select(record => new { record.Id, record.Content, record.Description }));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Semantic memory search failed: {ex.Message}" });
            }
        }

        [HttpPost("memory/update")]
        public async Task<IActionResult> UpdateMemory(
            [FromBody] KernelMemoryUpdateRequest? request,
            [FromQuery] string? ownerId,
            CancellationToken cancellationToken)
        {
            if (!TryNormalizeOwnerId(ownerId, out var validatedOwnerId))
            {
                return Unauthorized(new { Error = "A valid authenticated user identity is required." });
            }

            if (request == null || string.IsNullOrWhiteSpace(request.Id) || string.IsNullOrWhiteSpace(request.Content))
            {
                return BadRequest(new { Error = "Memory ID and content are required." });
            }

            try
            {
                bool updated = await _memoryService.UpdateMemoryAsync(request.Id, request.Content, request.Description ?? string.Empty, validatedOwnerId, cancellationToken);
                return updated ? Ok(new { Message = "Memory updated." }) : NotFound(new { Error = "Memory not found." });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Failed to update memory: {ex.Message}" });
            }
        }

        [HttpPost("memory/delete")]
        public async Task<IActionResult> DeleteMemory(
            [FromBody] KernelMemoryDeleteRequest? request,
            [FromQuery] string? ownerId,
            CancellationToken cancellationToken)
        {
            if (!TryNormalizeOwnerId(ownerId, out var validatedOwnerId))
            {
                return Unauthorized(new { Error = "A valid authenticated user identity is required." });
            }

            if (request == null || string.IsNullOrWhiteSpace(request.Id))
            {
                return BadRequest(new { Error = "Memory ID is required." });
            }

            try
            {
                bool deleted = await _memoryService.DeleteMemoryAsync(request.Id, validatedOwnerId, cancellationToken);
                return deleted ? Ok(new { Message = "Memory deleted." }) : NotFound(new { Error = "Memory not found." });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Failed to delete memory: {ex.Message}" });
            }
        }

        private static bool TryNormalizeOwnerId(string? ownerId, out string validatedOwnerId)
        {
            if (Guid.TryParse(ownerId, out var parsedOwnerId) && parsedOwnerId != Guid.Empty)
            {
                validatedOwnerId = parsedOwnerId.ToString("D");
                return true;
            }

            validatedOwnerId = string.Empty;
            return false;
        }

        [HttpGet("plugins")]
        public IActionResult GetRegisteredPlugins()
        {
            var plugins = _kernel.Plugins.Select(p => new
            {
                PluginName = p.Name,
                Description = p.Description,
                Functions = p.Select(f => new
                {
                    f.Name,
                    f.Description
                })
            });

            return Ok(plugins);
        }
    }

    public class KernelGoalRequest
    {
        public string? Goal { get; set; }
    }

    public class KernelWorkflowRequest
    {
        public string? Input { get; set; }
        public string? InitialState { get; set; }
    }

    public class KernelMemorySaveRequest
    {
        public string? Content { get; set; }
        public string? Description { get; set; }
    }

    public class KernelMemoryUpdateRequest
    {
        public string? Id { get; set; }
        public string? Content { get; set; }
        public string? Description { get; set; }
    }

    public class KernelMemoryDeleteRequest
    {
        public string? Id { get; set; }
    }
}