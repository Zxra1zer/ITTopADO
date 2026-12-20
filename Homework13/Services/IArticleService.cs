using Homework13.Dtos;

namespace Homework13.Services;

public interface IArticleService
{
    Task<List<ArticleDto>> GetAllAsync(CancellationToken ct = default);
    Task<ArticleDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ArticleDto> CreateAsync(CreateArticleDto dto, CancellationToken ct = default);
    Task<ArticleDto?> UpdateAsync(int id, UpdateArticleDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
