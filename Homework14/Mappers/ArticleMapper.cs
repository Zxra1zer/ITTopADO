using Homework14.Dtos;
using Homework14.Models;

namespace Homework14.Mappers;

public static class ArticleMapper
{
    public static ArticleDto ToDto(Article article)
    {
        return new ArticleDto
        {
            Id = article.Id,
            Title = article.Title,
            Content = article.Content,
            Author = article.Author,
            CreatedAt = article.CreatedAt,
            UpdatedAt = article.UpdatedAt
        };
    }

    public static Article ToEntity(CreateArticleDto dto)
    {
        return new Article
        {
            Title = dto.Title.Trim(),
            Content = dto.Content.Trim(),
            Author = dto.Author.Trim()
        };
    }

    public static void ApplyUpdate(Article article, UpdateArticleDto dto)
    {
        article.Title = dto.Title.Trim();
        article.Content = dto.Content.Trim();
        article.Author = dto.Author.Trim();
    }
}
