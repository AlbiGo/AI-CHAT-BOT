using HrAiBot.Api.Data;
using HrAiBot.Api.Models.Entities;

namespace HrAiBot.Api.Repositories;

public sealed class ChatRepository(AppDbContext db) : IChatRepository
{
    public async Task AddAsync(ChatLog log, CancellationToken cancellationToken = default)
    {
        db.ChatLogs.Add(log);
        await db.SaveChangesAsync(cancellationToken);
    }
}
