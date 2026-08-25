namespace HrAiBot.Api.Models.Dtos;

public sealed class DocumentInfoDto
{
    public required string Id { get; init; }
    public required string FileName { get; init; }
    public required DateTimeOffset UploadedAt { get; init; }
    public required int ChunkCount { get; init; }
    public bool CanDownload { get; init; }
}

public sealed class ChatRequestDto
{
    public required string Question { get; init; }
    public string Language { get; init; } = "en";
}

public sealed class SourceDocumentDto
{
    public required string Id { get; init; }
    public required string FileName { get; init; }
    public bool CanDownload { get; init; }
}

public sealed class ChatResponseDto
{
    public required string Answer { get; init; }
    public required IReadOnlyList<SourceDocumentDto> Sources { get; init; }
}

public sealed class UploadResponseDto
{
    public required DocumentInfoDto Document { get; init; }
}

public sealed class DocumentFileDto
{
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
    public required byte[] Content { get; init; }
}
