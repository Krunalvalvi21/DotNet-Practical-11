using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practical11_SmartCampus.Data;

namespace Practical11_SmartCampus.Controllers;

public class HomeController(CampusDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Total = await context.ServiceRequests.CountAsync();
        ViewBag.Pending = await context.ServiceRequests.CountAsync(x => x.Status == "Pending");
        ViewBag.InProgress = await context.ServiceRequests.CountAsync(x => x.Status == "In Progress");
        ViewBag.Resolved = await context.ServiceRequests.CountAsync(x => x.Status == "Resolved");
        ViewBag.RecentRequests = await context.ServiceRequests
            .OrderByDescending(x => x.CreatedAt).Take(5).ToListAsync();
        ViewBag.UpcomingEvents = await context.CampusEvents
            .Where(x => x.EventDate >= DateTime.Today)
            .OrderBy(x => x.EventDate).Take(4).ToListAsync();

        return View();
    }

    public IActionResult Error() => View();
}
