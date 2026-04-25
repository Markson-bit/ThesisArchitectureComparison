using Z_Shared.Entities;
namespace Payments.Api.Repositories.Interfaces;
public interface IPaymentRepository
{
    Task<IReadOnlyList<Payment>> GetPaymentsAsync(int take);
}
