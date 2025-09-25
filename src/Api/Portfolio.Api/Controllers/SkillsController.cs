using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Data;
using Portfolio.Api.Extensions;
using Portfolio.Contracts;

namespace Portfolio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public SkillsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SkillDto>>> GetSkills()
    {
        var skills = await _dbContext.Skills.AsNoTracking()
            .OrderByDescending(s => s.Level)
            .ThenByDescending(s => s.Years)
            .Select(s => s.ToDto())
            .ToListAsync();
        return Ok(skills);
    }
}
