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
        public async Task<IActionResult> SaveMemory([FromBody] KernelMemorySaveRequest? request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Content))
            {
                return BadRequest(new { Error = "Memory content is required." });
            }

            try
            {
                await _memoryService.SaveMemoryAsync(request.Content, request.Description ?? string.Empty);
                return Ok(new { Message = "Memory saved to semantic vector store." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Failed to save memory: {ex.Message}" });
            }
        }

        [HttpGet("memory/search")]
        public async Task<IActionResult> SearchMemory([FromQuery] string query, [FromQuery] int maxResults = 3)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest(new { Error = "Query parameter is required." });
            }

            try
            {
                var records = await _memoryService.SearchMemoryAsync(query, maxResults);
                return Ok(records);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Semantic memory search failed: {ex.Message}" });
            }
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
}