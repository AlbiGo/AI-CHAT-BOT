namespace HrAiBot.Api.Models.Entities;

public sealed class Document
{
    public Guid Id { get; set; }
    public required string FileName { get; set; }
    public string ContentType { get; set; } = "application/octet-stream";
    public string? StoragePath { get; set; }
    public DateTimeOffset UploadedAt { get; set; }
    public ICollection<DocumentChunk> Chunks { get; set; } = new List<DocumentChunk>();
}
