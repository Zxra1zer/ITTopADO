using Homework13.Models;

namespace Homework13.Repositories;

public interface IArticleRepository
{
    Task<List<Article>> GetAllAsync(CancellationToken ct = default);
    Task<Article?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Article> AddAsync(Article article, CancellationToken ct = default);
    Task UpdateAsync(Article article, CancellationToken ct = default);
    Task DeleteAsync(Article article, CancellationToken ct = default);
}
