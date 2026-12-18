using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using PlantRecommender.Services;

namespace PlantRecommender.Agents
{
    public class PlantAgent
    {
        private readonly Kernel kernel;
        private readonly IChatCompletionService chatService;

        public PlantAgent(
            IConfiguration configuration,
            PersonalizedRecommenderService recommenderService)
        {
            // Retrieve configuration
            string apiKey = configuration["Groq:ApiKey"]
                ?? throw new InvalidOperationException("Missing Groq API key.");

            string modelId = configuration["Groq:ModelId"]
                ?? "openai/gpt-oss-20b";

            string endpoint = configuration["Groq:Endpoint"]
                ?? "https://api.groq.com/openai/v1";

            // Create kernel builder
            var builder = Kernel.CreateBuilder();

            // Configure Groq connection
            #pragma warning disable SKEXP0010

            builder.AddOpenAIChatCompletion(//verbinding maken met groq
                modelId: modelId,
                endpoint: new Uri(endpoint),
                apiKey: apiKey);

            #pragma warning restore SKEXP0010

            // Register the recommendation plugin
            builder.Plugins.AddFromObject(
                new PlantRecommendationPlugin(recommenderService),
                "PlantRecommender");

            // Build the kernel
            kernel = builder.Build();

            chatService =
                kernel.GetRequiredService<IChatCompletionService>();
        }

        public ChatHistory CreateHistory()
        {
            var history = new ChatHistory();
            //de system prompt 
            history.AddSystemMessage("""
                You are a friendly houseplant recommendation assistant.

                Your task is to help users find houseplants that match
                their environment and personal preferences.

                Follow these rules:

                - Use the recommendation tool to select plants.
                - Never invent plant recommendations or match scores.
                - Ask clarifying questions when necessary.
                - Never invent missing environmental measurements.
                - Ask whether the user has cats or dogs if unknown.
                - Keep previously provided preferences when the user
                  changes only one preference.
                - Call the recommendation tool again when preferences change.
                - Explain the recommendations in clear language.
                - Never guarantee that a plant is completely safe for pets.
                - Respond in the language used by the user.
                - Keep answers concise.
                """);

            return history;
        }

        public async Task<string> AskAsync(
            string message, ChatHistory history)
        {
            // Add user message to conversation
            history.AddUserMessage(message);

            // Enable automatic function calling
            var settings = new PromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
            };

            // Send conversation to the model
            var response = await chatService.GetChatMessageContentAsync(
                history,
                settings,
                kernel);

            string answer = response.Content
                ?? "No response received.";

            // Store assistant response
            history.AddAssistantMessage(answer);

            return answer;
        }
    }
}