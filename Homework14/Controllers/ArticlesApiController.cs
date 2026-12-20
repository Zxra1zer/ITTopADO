using Homework14.Caching;
using Homework14.Dtos;
using Homework14.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Homework14.Controllers;

[ApiController]
[Route("api/articles")]
public class ArticlesApiController : ControllerBase
{
    private readonly IArticleService _articleService;
    private readonly IOutputCacheStore _outputCacheStore;

    public ArticlesApiController(
        IArticleService articleService,
        IOutputCacheStore outputCacheStore)
    {
        _articleService = articleService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpGet]
    [OutputCache(PolicyName = CachePolicies.ArticlesList)]
    public async Task<ActionResult<List<ArticleDto>>> GetAll(CancellationToken ct)
    {
        var articles = await _articleService.GetAllAsync(ct);
        return Ok(articles);
    }

    [HttpGet("{id:int}")]
    [OutputCache(PolicyName = CachePolicies.ArticleDetails)]
    public async Task<ActionResult<ArticleDto>> GetById(int id, CancellationToken ct)
    {
        var article = await _articleService.GetByIdAsync(id, ct);
        if (article is null)
        {
            return NotFound();
        }

        return Ok(article);
    }

    [HttpPost]
    public async Task<ActionResult<ArticleDto>> Create([FromBody] CreateArticleDto dto, CancellationToken ct)
    {
        try
        {
            var created = await _articleService.CreateAsync(dto, ct);
            await _outputCacheStore.EvictByTagAsync(CachePolicies.ArticlesOutputTag, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateArticleDto dto, CancellationToken ct)
    {
        try
        {
            var updated = await _articleService.UpdateAsync(id, dto, ct);
            if (updated is null)
            {
                return NotFound();
            }

            await _outputCacheStore.EvictByTagAsync(CachePolicies.ArticlesOutputTag, ct);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _articleService.DeleteAsync(id, ct);
        if (!deleted)
        {
            return NotFound();
        }

        await _outputCacheStore.EvictByTagAsync(CachePolicies.ArticlesOutputTag, ct);
        return NoContent();
    }
}
