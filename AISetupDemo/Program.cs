using Microsoft.Extensions.Configuration;
using Azure.AI.OpenAI;
using Azure;
using OpenAI.Chat;

// Load configuration from appsettings.json
var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

// Load configuration values into separate variables
var endpoint = config["AzureOpenAI:Endpoint"];
var apiKey = config["AzureOpenAI:ApiKey"];
var deploymentName = config["AzureOpenAI:DeploymentName"];

// Validate that required configuration is present
if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(apiKey))
{
    throw new InvalidOperationException("Azure OpenAI endpoint and API key must be configured in appsettings.json");
}

// Create and initialize Azure OpenAI client
var client = new AzureOpenAIClient(
    new Uri(endpoint),
    new AzureKeyCredential(apiKey)
);

var chatClient = client.GetChatClient(deploymentName);

//System prompt -  Sets the AI personality
var messages = new List<ChatMessage>
{
    new SystemChatMessage("You are a helpful .NET developer assistant. Keep answers concise and relevant.")
};

Console.WriteLine("AI Assistant initialized. Type your question: (or 'exit' to quit)");

while (true)
{
    Console.Write("You: ");
    var input = Console.ReadLine();
    if (input?.ToLower() == "exit")
        break;

    messages.Add(new UserChatMessage(input));
    var response = await chatClient.CompleteChatAsync(messages);
    var rawResponse = response.GetRawResponse();
    var responseContent = rawResponse.Content.ToString();
    Console.WriteLine("AI: " + response.Value.Content[0].Text);

    //add response to history => enables context-aware follow-up questions
    messages.Add(new AssistantChatMessage(response));
}