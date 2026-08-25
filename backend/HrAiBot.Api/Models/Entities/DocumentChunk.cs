namespace HrAiBot.Api.Models.Entities;

public sealed class DocumentChunk
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public Document? Document { get; set; }
    public required string Text { get; set; }
    public int ChunkIndex { get; set; }

    /// <summary>JSON-serialized float[] embedding vector.</summary>
    public required string EmbeddingJson { get; set; }
}
