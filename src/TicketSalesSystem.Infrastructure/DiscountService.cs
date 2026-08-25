using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using TicketSalesSystem.Application;

namespace TicketSalesSystem.Infrastructure;

public class DiscountService(UserManager<AppUser> userManager, IConfiguration configuration) : IDiscountService
{
    public async Task<decimal> ApplyAsync(string userId, decimal basePrice, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(userId) ?? throw new AppException("Kullanıcı bulunamadı.", 401);
        if (!await userManager.IsInRoleAsync(user, "Student")) return basePrice;
        var discount = await GetStudentDiscountAsync(ct);
        if (!discount.Active) return basePrice;
        return Math.Round(basePrice * (1m - discount.Percentage / 100m), 2, MidpointRounding.AwayFromZero);
    }

    public Task<DiscountInfo> GetStudentDiscountAsync(CancellationToken ct = default)
    {
        var raw = configuration["Discounts:StudentPercentage"];
        var percentage = decimal.TryParse(raw, out var parsed) ? Math.Clamp(parsed, 0m, 100m) : 10m;
        return Task.FromResult(new DiscountInfo(percentage, percentage > 0));
    }
}
