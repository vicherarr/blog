using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Data;
using Portfolio.Api.Extensions;
using Portfolio.Contracts;

namespace Portfolio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TalksController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public TalksController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TalkDto>>> GetTalks()
    {
        var talks = await _dbContext.Talks.AsNoTracking()
            .OrderByDescending(t => t.Date)
            .Select(t => t.ToDto())
            .ToListAsync();
        return Ok(talks);
    }
}
