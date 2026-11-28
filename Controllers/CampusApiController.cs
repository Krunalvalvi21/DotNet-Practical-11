using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practical11_SmartCampus.Data;
using Practical11_SmartCampus.Models;

namespace Practical11_SmartCampus.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CampusApiController(CampusDbContext context) : ControllerBase
{
    // GET: /api/CampusApi/requests
    [HttpGet("requests")]
    public async Task<ActionResult<IEnumerable<ServiceRequest>>> GetRequests()
        => await context.ServiceRequests
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

    // GET: /api/CampusApi/requests/1
    [HttpGet("requests/{id:int}")]
    public async Task<ActionResult<ServiceRequest>> GetRequest(int id)
    {
        var request = await context.ServiceRequests.FindAsync(id);
        return request == null ? NotFound() : Ok(request);
    }

    // POST: /api/CampusApi/requests
    [HttpPost("requests")]
    public async Task<ActionResult<ServiceRequest>> CreateRequest(ServiceRequest request)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        request.Id = 0;
        request.CreatedAt = DateTime.Now;
        context.ServiceRequests.Add(request);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRequest), new { id = request.Id }, request);
    }
}
