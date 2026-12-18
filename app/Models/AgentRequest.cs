using System.ComponentModel.DataAnnotations;

namespace PlantRecommender.Models
{
    public class AgentRequest
    {
        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = "";

        public List<AgentTurn> History { get; set; } = new();
    }

    public class AgentTurn
    {
        [Required]
        [StringLength(1000)]
        public string UserMessage { get; set; } = "";

        [Required]
        [StringLength(10000)]
        public string AssistantMessage { get; set; } = "";
    }
}