using Payments.Api.Repositories.Interfaces;
using Payments.Api.Services.Interfaces;
using Z_Shared.Mappers;
using Z_Shared.ViewModels;
namespace Payments.Api.Services;
public class PaymentService(IPaymentRepository repository) : IPaymentService
{
    public async Task<IReadOnlyList<PaymentViewModel>> GetPaymentsAsync(int take) => (await repository.GetPaymentsAsync(take)).Select(ModelMapper.ToViewModel).ToList();
}
