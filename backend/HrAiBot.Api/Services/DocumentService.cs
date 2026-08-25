using System.Text.Json;
using HrAiBot.Api.Models.Dtos;
using HrAiBot.Api.Models.Entities;
using HrAiBot.Api.Repositories;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Embeddings;

namespace HrAiBot.Api.Services;

public interface IDocumentService
{
    Task<DocumentInfoDto> UploadAsync(Stream stream, string fileName, string? contentType, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DocumentInfoDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<DocumentFileDto?> GetFileAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class DocumentService(
    IDocumentRepository documentRepository,
    IDocumentTextExtractor textExtractor,
    Kernel kernel,
    IWebHostEnvironment environment,
    ILogger<DocumentService> logger) : IDocumentService
{
    public async Task<DocumentInfoDto> UploadAsync(
        Stream stream,
        string fileName,
        string? contentType,
        CancellationToken cancellationToken = default)
    {
        await using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer, cancellationToken);
        buffer.Position = 0;

        var text = textExtractor.ExtractText(buffer, fileName);
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException("No readable text found in the document.");
        }

        var embeddings = kernel.GetRequiredService<ITextEmbeddingGenerationService>();
        var chunks = ChunkText(text, 800, 120);
        var documentId = Guid.NewGuid();
        var documentChunks = new List<DocumentChunk>();

        for (var i = 0; i < chunks.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var embedding = await embeddings.GenerateEmbeddingAsync(chunks[i], cancellationToken: cancellationToken);
            documentChunks.Add(new DocumentChunk
            {
                Id = Guid.NewGuid(),
                DocumentId = documentId,
                Text = chunks[i],
                ChunkIndex = i,
                EmbeddingJson = JsonSerializer.Serialize(embedding.ToArray())
            });
        }

        var storagePath = await SaveOriginalFileAsync(documentId, fileName, buffer, cancellationToken);
        var document = new Document
        {
            Id = documentId,
            FileName = fileName,
            ContentType = string.IsNullOrWhiteSpace(contentType)
                ? GuessContentType(fileName)
                : contentType,
            StoragePath = storagePath,
            UploadedAt = DateTimeOffset.UtcNow,
            Chunks = documentChunks
        };

        await documentRepository.AddAsync(document, cancellationToken);
        logger.LogInformation("Saved {FileName} with {ChunkCount} chunks", fileName, documentChunks.Count);

        return ToDto(document);
    }

    public async Task<IReadOnlyList<DocumentInfoDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var documents = await documentRepository.ListAsync(cancellationToken);
        return documents.Select(ToDto).ToList();
    }

    public async Task<DocumentFileDto?> GetFileAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await documentRepository.GetByIdAsync(id, cancellationToken);
        if (document is null || string.IsNullOrWhiteSpace(document.StoragePath))
        {
            return null;
        }

        var fullPath = ResolveStoragePath(document.StoragePath);
        if (!File.Exists(fullPath))
        {
            return null;
        }

        var content = await File.ReadAllBytesAsync(fullPath, cancellationToken);
        return new DocumentFileDto
        {
            FileName = document.FileName,
            ContentType = document.ContentType,
            Content = content
        };
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await documentRepository.GetByIdAsync(id, cancellationToken);
        if (document is null)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(document.StoragePath))
        {
            var fullPath = ResolveStoragePath(document.StoragePath);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        return await documentRepository.DeleteAsync(id, cancellationToken);
    }

    private async Task<string> SaveOriginalFileAsync(
        Guid documentId,
        string fileName,
        MemoryStream buffer,
        CancellationToken cancellationToken)
    {
        var uploadsDir = Path.Combine(environment.ContentRootPath, "App_Data", "uploads");
        Directory.CreateDirectory(uploadsDir);

        var safeName = Path.GetFileName(fileName);
        var relativePath = Path.Combine("App_Data", "uploads", $"{documentId:N}_{safeName}");
        var fullPath = Path.Combine(environment.ContentRootPath, relativePath);

        buffer.Position = 0;
        await using var file = File.Create(fullPath);
        await buffer.CopyToAsync(file, cancellationToken);

        return relativePath;
    }

    private string ResolveStoragePath(string storagePath) =>
        Path.IsPathRooted(storagePath)
            ? storagePath
            : Path.Combine(environment.ContentRootPath, storagePath);

    private static DocumentInfoDto ToDto(Document document) => new()
    {
        Id = document.Id.ToString("N"),
        FileName = document.FileName,
        UploadedAt = document.UploadedAt,
        ChunkCount = document.Chunks.Count,
        CanDownload = !string.IsNullOrWhiteSpace(document.StoragePath)
    };

    private static string GuessContentType(string fileName) =>
        Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".txt" => "text/plain",
            ".md" => "text/markdown",
            ".csv" => "text/csv",
            _ => "application/octet-stream"
        };

    private static List<string> ChunkText(string text, int chunkSize, int overlap)
    {
        var normalized = string.Join(' ', text.Split([' ', '\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries));
        var chunks = new List<string>();

        if (normalized.Length <= chunkSize)
        {
            chunks.Add(normalized);
            return chunks;
        }

        for (var start = 0; start < normalized.Length; start += chunkSize - overlap)
        {
            var length = Math.Min(chunkSize, normalized.Length - start);
            chunks.Add(normalized.Substring(start, length));
            if (start + length >= normalized.Length)
            {
                break;
            }
        }

        return chunks;
    }
}
