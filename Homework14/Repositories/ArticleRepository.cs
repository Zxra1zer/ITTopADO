using Homework14.Data;
using Homework14.Models;
using Microsoft.EntityFrameworkCore;

namespace Homework14.Repositories;

public class ArticleRepository : IArticleRepository
{
    private readonly AppDbContext _db;

    public ArticleRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Article>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Articles
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .ToListAsync(ct);
    }

    public async Task<Article?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _db.Articles.FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<Article> AddAsync(Article article, CancellationToken ct = default)
    {
        _db.Articles.Add(article);
        await _db.SaveChangesAsync(ct);
        return article;
    }

    public async Task UpdateAsync(Article article, CancellationToken ct = default)
    {
        _db.Articles.Update(article);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Article article, CancellationToken ct = default)
    {
        _db.Articles.Remove(article);
        await _db.SaveChangesAsync(ct);
    }
}
