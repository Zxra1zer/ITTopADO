using Homework13.Data;
using Homework13.Dtos;
using Homework13.Mappers;
using Homework13.Repositories;

namespace Homework13.Services;

public class ArticleService : IArticleService
{
    private readonly IArticleRepository _repository;

    public ArticleService(IArticleRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ArticleDto>> GetAllAsync(CancellationToken ct = default)
    {
        var articles = await _repository.GetAllAsync(ct);
        return articles.Select(ArticleMapper.ToDto).ToList();
    }

    public async Task<ArticleDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var article = await _repository.GetByIdAsync(id, ct);
        return article is null ? null : ArticleMapper.ToDto(article);
    }

    public async Task<ArticleDto> CreateAsync(CreateArticleDto dto, CancellationToken ct = default)
    {
        ValidateArticleFields(dto.Title, dto.Content, dto.Author);

        var article = ArticleMapper.ToEntity(dto);
        article.CreatedAt = DateTime.UtcNow;

        var created = await _repository.AddAsync(article, ct);
        return ArticleMapper.ToDto(created);
    }

    public async Task<ArticleDto?> UpdateAsync(int id, UpdateArticleDto dto, CancellationToken ct = default)
    {
        ValidateArticleFields(dto.Title, dto.Content, dto.Author);

        var existing = await _repository.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return null;
        }

        ArticleMapper.ApplyUpdate(existing, dto);
        existing.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(existing, ct);
        return ArticleMapper.ToDto(existing);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await _repository.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return false;
        }

        await _repository.DeleteAsync(existing, ct);
        return true;
    }

    private static void ValidateArticleFields(string title, string content, string author)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Заголовок статьи не может быть пустым.", nameof(title));
        }

        if (title.Trim().Length > AppDbContext.TitleMaxLength)
        {
            throw new ArgumentException($"Заголовок статьи не должен превышать {AppDbContext.TitleMaxLength} символов.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Текст статьи не может быть пустым.", nameof(content));
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Имя автора не может быть пустым.", nameof(author));
        }

        if (author.Trim().Length > AppDbContext.AuthorMaxLength)
        {
            throw new ArgumentException($"Имя автора не должно превышать {AppDbContext.AuthorMaxLength} символов.", nameof(author));
        }
    }
}
