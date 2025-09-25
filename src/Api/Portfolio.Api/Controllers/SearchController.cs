using Microsoft.AspNetCore.Mvc;
using Portfolio.Api.Services;
using Portfolio.Contracts;

namespace Portfolio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly SearchService _searchService;

    public SearchController(SearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SearchResultDto>>> Search([FromQuery] string q, CancellationToken cancellationToken)
    {
        var results = await _searchService.SearchAsync(q, cancellationToken);
        return Ok(results);
    }
}
