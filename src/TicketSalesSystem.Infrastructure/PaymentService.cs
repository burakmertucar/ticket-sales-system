using TicketSalesSystem.Application;

namespace TicketSalesSystem.Infrastructure;

public class MockPaymentService : IPaymentService
{
    public Task<bool> PayAsync(decimal amount, bool shouldSucceed, CancellationToken ct = default)
        => Task.FromResult(shouldSucceed && amount >= 0);
}
