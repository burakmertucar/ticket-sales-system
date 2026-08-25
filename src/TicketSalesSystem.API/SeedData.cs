using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TicketSalesSystem.Domain;
using TicketSalesSystem.Infrastructure;

namespace TicketSalesSystem.API;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "User", "Student" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        const string adminEmail = "admin@tickets.local";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new AppUser { UserName = adminEmail, Email = adminEmail, FullName = "System Admin", EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, "Admin123!");
            if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!await db.Venues.AnyAsync())
        {
            var venue = new Venue { Name = "Demo Arena", Address = "Demo Address" };
            var seated = new Section { Venue = venue, Name = "Tribün A", Type = SectionType.Seated, Capacity = 20 };
            var standing = new Section { Venue = venue, Name = "Ayakta Alan", Type = SectionType.Standing, Capacity = 100 };
            db.AddRange(venue, seated, standing);

            for (int i = 1; i <= 20; i++)
                db.Seats.Add(new Seat { Section = seated, RowName = ((char)('A' + (i - 1) / 10)).ToString(), SeatNumber = ((i - 1) % 10) + 1 });

            var ev = new Event
            {
                Venue = venue,
                Name = "Demo Konser",
                Description = "Sistemi denemek için örnek etkinlik.",
                EventDateUtc = DateTime.UtcNow.AddDays(30),
                IsPublished = true
            };
            db.Events.Add(ev);
            var es1 = new EventSection { Event = ev, Section = seated, Price = 500, SaleCapacity = 20 };
            var es2 = new EventSection { Event = ev, Section = standing, Price = 250, SaleCapacity = 100 };
            db.EventSections.AddRange(es1, es2);
            db.StandingInventories.Add(new StandingInventory { EventSection = es2 });
            await db.SaveChangesAsync();

            var seats = await db.Seats.Where(s => s.SectionId == seated.Id).ToListAsync();
            db.EventSeats.AddRange(seats.Select(s => new EventSeat { EventId = ev.Id, SeatId = s.Id }));
            await db.SaveChangesAsync();
        }
    }
}
