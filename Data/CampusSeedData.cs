using Practical11_SmartCampus.Models;

namespace Practical11_SmartCampus.Data;

public static class CampusSeedData
{
    public static void Initialize(CampusDbContext db)
    {
        if (!db.ServiceRequests.Any())
        {
            db.ServiceRequests.Add(new ServiceRequest
            {
                StudentName = "Kirtan Chauhan",
                Department = "Computer Engineering",
                Issue = "Wi-Fi Connectivity",
                Description = "Unable to connect to the campus Wi-Fi in the library.",
                Status = "Pending",
                CreatedAt = DateTime.Now
            });
        }

        if (!db.CampusEvents.Any())
        {
            db.CampusEvents.AddRange(
                new CampusEvent
                {
                    Title = "Tech Innovation Day",
                    Location = "Main Auditorium",
                    Description = "Student project showcase and technology demonstrations.",
                    EventDate = new DateTime(2026, 11, 29)
                },
                new CampusEvent
                {
                    Title = "Campus Sports Meet",
                    Location = "University Sports Ground",
                    Description = "Inter-department sports activities and competitions.",
                    EventDate = new DateTime(2026, 12, 6)
                });
        }

        db.SaveChanges();
    }
}
