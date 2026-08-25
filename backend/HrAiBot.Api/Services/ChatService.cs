using System.Text.Json;
using HrAiBot.Api.Models.Dtos;
using HrAiBot.Api.Models.Entities;
using HrAiBot.Api.Repositories;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Embeddings;

namespace HrAiBot.Api.Services;

public interface IChatService
{
    Task<ChatResponseDto> AskAsync(string question, string language, CancellationToken cancellationToken = default);
}

public sealed class ChatService(
    IDocumentRepository documentRepository,
    IChatRepository chatRepository,
    Kernel kernel) : IChatService
{
    private static readonly HashSet<string> SupportedLanguages = new(StringComparer.OrdinalIgnoreCase)
    {
        "en", "sq", "it"
    };

    public async Task<ChatResponseDto> AskAsync(
        string question,
        string language,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException("Question is required.", nameof(question));
        }

        var lang = NormalizeLanguage(language);

        var chunks = await documentRepository.GetAllChunksAsync(cancellationToken);
        if (chunks.Count == 0)
        {
            return new ChatResponseDto
            {
                Answer = Localized(lang,
                    en: "No HR documents are loaded yet. Upload a policy or handbook first, then ask again.",
                    sq: "Nuk ka ende dokumente HR. Ngarkoni një politikë ose doracak, pastaj pyetni përsëri.",
                    it: "Non ci sono ancora documenti HR. Carica prima una policy o un manuale, poi riprova."),
                Sources = []
            };
        }

        var embeddings = kernel.GetRequiredService<ITextEmbeddingGenerationService>();
        var chat = kernel.GetRequiredService<IChatCompletionService>();

        var questionEmbedding = await embeddings.GenerateEmbeddingAsync(question, cancellationToken: cancellationToken);
        var topChunks = chunks
            .Select(chunk => (Chunk: chunk, Score: CosineSimilarity(questionEmbedding, DeserializeEmbedding(chunk.EmbeddingJson))))
            .OrderByDescending(x => x.Score)
            .Take(4)
            .Where(x => x.Score > 0.2f)
            .Select(x => x.Chunk)
            .ToList();

        if (topChunks.Count == 0)
        {
            return new ChatResponseDto
            {
                Answer = Localized(lang,
                    en: "I could not find relevant information in the uploaded HR documents for that question.",
                    sq: "Nuk gjeta informacion relevant në dokumentet HR të ngarkuara për këtë pyetje.",
                    it: "Non ho trovato informazioni rilevanti nei documenti HR caricati per questa domanda."),
                Sources = []
            };
        }

        var context = string.Join(
            "\n\n---\n\n",
            topChunks.Select((c, i) => $"Source {i + 1} ({c.Document?.FileName ?? "document"}):\n{c.Text}"));

        var languageName = lang switch
        {
            "sq" => "Albanian",
            "it" => "Italian",
            _ => "English"
        };

        var history = new ChatHistory();
        history.AddSystemMessage(
            $"""
            You are an HR assistant. Answer ONLY using the provided document context.
            If the answer is not in the context, say you do not have that information in the uploaded documents.
            Be concise and professional. Mention the source file names when helpful.
            Always reply in {languageName}.
            """);
        history.AddUserMessage($"Context:\n{context}\n\nQuestion: {question}");

        var result = await chat.GetChatMessageContentAsync(history, cancellationToken: cancellationToken);
        var sources = topChunks
            .Where(c => c.Document is not null)
            .GroupBy(c => c.DocumentId)
            .Select(g =>
            {
                var doc = g.First().Document!;
                return new SourceDocumentDto
                {
                    Id = doc.Id.ToString("N"),
                    FileName = doc.FileName,
                    CanDownload = !string.IsNullOrWhiteSpace(doc.StoragePath)
                };
            })
            .ToList();

        var response = new ChatResponseDto
        {
            Answer = result.Content ?? Localized(lang,
                en: "No answer generated.",
                sq: "Nuk u gjenerua asnjë përgjigje.",
                it: "Nessuna risposta generata."),
            Sources = sources
        };

        await chatRepository.AddAsync(new ChatLog
        {
            Id = Guid.NewGuid(),
            Question = question,
            Answer = response.Answer,
            SourcesJson = JsonSerializer.Serialize(sources.Select(s => s.FileName)),
            CreatedAt = DateTimeOffset.UtcNow
        }, cancellationToken);

        return response;
    }

    private static string NormalizeLanguage(string? language)
    {
        if (string.IsNullOrWhiteSpace(language) || !SupportedLanguages.Contains(language))
        {
            return "en";
        }

        return language.ToLowerInvariant();
    }

    private static string Localized(string language, string en, string sq, string it) =>
        language switch
        {
            "sq" => sq,
            "it" => it,
            _ => en
        };

    private static float[] DeserializeEmbedding(string json) =>
        JsonSerializer.Deserialize<float[]>(json) ?? [];

    private static float CosineSimilarity(ReadOnlyMemory<float> a, float[] b)
    {
        var left = a.Span;
        var length = Math.Min(left.Length, b.Length);
        float dot = 0, magA = 0, magB = 0;

        for (var i = 0; i < length; i++)
        {
            dot += left[i] * b[i];
            magA += left[i] * left[i];
            magB += b[i] * b[i];
        }

        if (magA == 0 || magB == 0)
        {
            return 0;
        }

        return dot / (MathF.Sqrt(magA) * MathF.Sqrt(magB));
    }
}
