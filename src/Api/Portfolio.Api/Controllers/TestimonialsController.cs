using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Data;
using Portfolio.Api.Extensions;
using Portfolio.Contracts;

namespace Portfolio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestimonialsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public TestimonialsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TestimonialDto>>> GetTestimonials()
    {
        var testimonials = await _dbContext.Testimonials.AsNoTracking()
            .OrderBy(t => t.AuthorName)
            .Select(t => t.ToDto())
            .ToListAsync();
        return Ok(testimonials);
    }
}
