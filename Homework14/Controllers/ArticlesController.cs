using Homework14.Caching;
using Homework14.Dtos;
using Homework14.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Homework14.Controllers;

public class ArticlesController : Controller
{
    private readonly IArticleService _articleService;
    private readonly IOutputCacheStore _outputCacheStore;

    public ArticlesController(
        IArticleService articleService,
        IOutputCacheStore outputCacheStore)
    {
        _articleService = articleService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpGet("/")]
    [HttpGet("/Articles")]
    [HttpGet("/Articles/Index")]
    [OutputCache(PolicyName = CachePolicies.ArticlesList)]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var articles = await _articleService.GetAllAsync(ct);
        return View(articles);
    }

    [HttpGet("/Articles/Details/{id:int}")]
    [OutputCache(PolicyName = CachePolicies.ArticleDetails)]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var article = await _articleService.GetByIdAsync(id, ct);
        if (article is null)
        {
            return NotFound();
        }

        return View(article);
    }

    [HttpGet("/Articles/Create")]
    public IActionResult Create()
    {
        return View(new CreateArticleDto());
    }

    [HttpPost("/Articles/Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateArticleDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        try
        {
            var created = await _articleService.CreateAsync(dto, ct);
            await _outputCacheStore.EvictByTagAsync(CachePolicies.ArticlesOutputTag, ct);
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    [HttpGet("/Articles/Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var article = await _articleService.GetByIdAsync(id, ct);
        if (article is null)
        {
            return NotFound();
        }

        ViewBag.ArticleId = id;
        var dto = new UpdateArticleDto
        {
            Title = article.Title,
            Content = article.Content,
            Author = article.Author
        };

        return View(dto);
    }

    [HttpPost("/Articles/Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateArticleDto dto, CancellationToken ct)
    {
        ViewBag.ArticleId = id;

        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        try
        {
            var updated = await _articleService.UpdateAsync(id, dto, ct);
            if (updated is null)
            {
                return NotFound();
            }

            await _outputCacheStore.EvictByTagAsync(CachePolicies.ArticlesOutputTag, ct);
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    [HttpPost("/Articles/Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _articleService.DeleteAsync(id, ct);
        if (!deleted)
        {
            return NotFound();
        }

        await _outputCacheStore.EvictByTagAsync(CachePolicies.ArticlesOutputTag, ct);
        return RedirectToAction(nameof(Index));
    }
}
