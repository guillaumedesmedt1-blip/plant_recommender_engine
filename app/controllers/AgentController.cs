using Microsoft.AspNetCore.Mvc;
using PlantRecommender.Agents;
using PlantRecommender.Models;

namespace PlantRecommender.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentController : ControllerBase
    {
        private readonly IWebHostEnvironment environment;
        private readonly IConfiguration configuration;

        public AgentController(
            IWebHostEnvironment environment,
            IConfiguration configuration)
        {
            this.environment = environment;
            this.configuration = configuration;
        }
        
        [HttpPost]
        public async Task<IActionResult> Chat(
            [FromBody] AgentRequest request)
        {
            if (!environment.IsDevelopment() &&
                !configuration.GetValue<bool>("Agent:Enabled"))
            {
                return NotFound();
            }
            var previousTurns = request.History
                ?? new List<AgentTurn>();

            // Limit conversation history
            if (previousTurns.Count > 6)
            {
                return BadRequest(
                    "A maximum of six previous turns is allowed.");
            }

            if (previousTurns.Any(turn => turn == null))
            {
                return BadRequest("Invalid conversation history.");
            }

            // Retrieve the agent
            var agent = HttpContext.RequestServices
                .GetRequiredService<PlantAgent>();

            // Create a new conversation
            var history = agent.CreateHistory();

            // Restore previous messages
            foreach (var turn in previousTurns)
            {
                history.AddUserMessage(turn.UserMessage);
                history.AddAssistantMessage(turn.AssistantMessage);
            }

            // Ask the AI agent
            string answer = await agent.AskAsync(
                request.Message,
                history);

            // Store the latest conversation turn
            previousTurns.Add(new AgentTurn
            {
                UserMessage = request.Message,
                AssistantMessage = answer
            });

            // Keep only the six most recent turns
            var updatedHistory = previousTurns
                .TakeLast(6)
                .ToList();

            return Ok(new
            {
                answer = answer,
                history = updatedHistory
            });
        }
    }
}