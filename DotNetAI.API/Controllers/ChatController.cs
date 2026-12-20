using Azure.AI.OpenAI;
using Microsoft.AspNetCore.Mvc;
using OpenAI.Chat;
using static DotNetAI.API.Models.ChatModel;

namespace DotNetAI.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly AzureOpenAIClient _client;
        private readonly IConfiguration _configuration;
        public ChatController(AzureOpenAIClient client, IConfiguration configuration)
        {
            _client = client;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> Chat(ChatRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var chatClient = _client.GetChatClient(_configuration["AzureOpenAI:DeploymentName"]);
            var messages = new List<ChatMessage>
            {
                //initialize with a system chat
                new SystemChatMessage("You are a helpful .NET assistant."),
                //user content goes here
                new UserChatMessage(request.Message)
            };

            var response = await chatClient.CompleteChatAsync(messages);
            return Ok(new ChatResponse(response.Value.Content.First().Text, "AzureOpenAI"));
        }
    }
}
