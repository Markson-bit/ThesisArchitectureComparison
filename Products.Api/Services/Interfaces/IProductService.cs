using Z_Shared.ViewModels;
namespace Products.Api.Services.Interfaces;
public interface IProductService
{
    Task<IReadOnlyList<ProductViewModel>> GetProductsAsync(int take);
    Task<IReadOnlyList<ProductViewModel>> SearchProductsAsync(string phrase, int take);
}
