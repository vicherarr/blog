using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Data;
using Portfolio.Api.Extensions;
using Portfolio.Contracts;

namespace Portfolio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TimelineController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public TimelineController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TimelineItemDto>>> GetTimeline()
    {
        var timeline = await _dbContext.Timeline.AsNoTracking()
            .OrderByDescending(t => t.Start)
            .Select(t => t.ToDto())
            .ToListAsync();
        return Ok(timeline);
    }
}
