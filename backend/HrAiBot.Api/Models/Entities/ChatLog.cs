namespace HrAiBot.Api.Models.Entities;

public sealed class ChatLog
{
    public Guid Id { get; set; }
    public required string Question { get; set; }
    public required string Answer { get; set; }
    public string SourcesJson { get; set; } = "[]";
    public DateTimeOffset CreatedAt { get; set; }
}
