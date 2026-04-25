using Z_Shared.ViewModels;
namespace Payments.Api.Services.Interfaces;
public interface IPaymentService
{
    Task<IReadOnlyList<PaymentViewModel>> GetPaymentsAsync(int take);
}
