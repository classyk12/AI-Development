using System.ComponentModel.DataAnnotations;

namespace DotNetAI.API.Models;

public class ChatModel
{
    public record ChatRequest([Required] string Message);
    public record ChatResponse(string Reply, string Provider);
}