using Microsoft.EntityFrameworkCore;
using Payments.Api.Repositories.Interfaces;
using Z_Shared.Data;
using Z_Shared.Entities;
namespace Payments.Api.Repositories;
public class PaymentRepository(ThesisDbContext dbContext) : IPaymentRepository
{
    public async Task<IReadOnlyList<Payment>> GetPaymentsAsync(int take) => await dbContext.Payments
        .AsNoTracking()
        .Include(x => x.PaymentMethod)
        .OrderBy(x => x.Id)
        .Take(take)
        .ToListAsync();
}
