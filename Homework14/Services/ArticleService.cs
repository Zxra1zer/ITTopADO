using Homework14.Data;
using Homework14.Dtos;
using Homework14.Mappers;
using Homework14.Repositories;
using Microsoft.Extensions.Caching.Hybrid;

namespace Homework14.Services;

public class ArticleService : IArticleService
{
    private const string AllArticlesKey = "articles:all";
    private const string ArticlesTag = "articles";

    private readonly IArticleRepository _repository;
    private readonly HybridCache _cache;
    private readonly ILogger<ArticleService> _logger;

    private static readonly HybridCacheEntryOptions CacheOptions = new()
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromMinutes(1)
    };

    public ArticleService(
        IArticleRepository repository,
        HybridCache cache,
        ILogger<ArticleService> logger)
    {
        _repository = repository;
        _cache = cache;
        _logger = logger;
    }

    private static string GetArticleKey(int id) => $"article:{id}";
    private static string GetArticleTag(int id) => $"article:{id}";

    public async Task<List<ArticleDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _cache.GetOrCreateAsync(
            AllArticlesKey,
            async token =>
            {
                _logger.LogInformation("Обращение к БД: загрузка списка статей");
                var articles = await _repository.GetAllAsync(token);
                return articles.Select(ArticleMapper.ToDto).ToList();
            },
            CacheOptions,
            [ArticlesTag],
            ct);
    }

    public async Task<ArticleDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var key = GetArticleKey(id);

        var article = await _cache.GetOrCreateAsync<ArticleDto?>(
            key,
            async token =>
            {
                _logger.LogInformation("Обращение к БД: загрузка статьи {ArticleId}", id);
                var entity = await _repository.GetByIdAsync(id, token);
                return entity is null ? null : ArticleMapper.ToDto(entity);
            },
            CacheOptions,
            [ArticlesTag, GetArticleTag(id)],
            ct);

        if (article is null)
        {
            await _cache.RemoveAsync(key, ct);
        }

        return article;
    }

    public async Task<ArticleDto> CreateAsync(CreateArticleDto dto, CancellationToken ct = default)
    {
        ValidateArticleFields(dto.Title, dto.Content, dto.Author);

        var article = ArticleMapper.ToEntity(dto);
        article.CreatedAt = DateTime.UtcNow;

        var created = await _repository.AddAsync(article, ct);

        await _cache.RemoveAsync(AllArticlesKey, ct);
        await _cache.RemoveByTagAsync(ArticlesTag, ct);
        _logger.LogInformation("Создана статья {ArticleId}. Кэш инвалидирован по тегу {Tag}", created.Id, ArticlesTag);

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

        await _cache.RemoveAsync(GetArticleKey(id), ct);
        await _cache.RemoveByTagAsync(ArticlesTag, ct);
        _logger.LogInformation("Обновлена статья {ArticleId}. Кэш инвалидирован", id);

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

        await _cache.RemoveAsync(GetArticleKey(id), ct);
        await _cache.RemoveByTagAsync(ArticlesTag, ct);
        _logger.LogInformation("Удалена статья {ArticleId}. Кэш инвалидирован", id);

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
