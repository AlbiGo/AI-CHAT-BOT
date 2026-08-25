using HrAiBot.Api.Models.Entities;

namespace HrAiBot.Api.Repositories;

public interface IChatRepository
{
    Task AddAsync(ChatLog log, CancellationToken cancellationToken = default);
}
