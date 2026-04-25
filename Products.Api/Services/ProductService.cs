using Products.Api.Repositories.Interfaces;
using Products.Api.Services.Interfaces;
using Z_Shared.Mappers;
using Z_Shared.ViewModels;
namespace Products.Api.Services;
public class ProductService(IProductRepository repository) : IProductService
{
    public async Task<IReadOnlyList<ProductViewModel>> GetProductsAsync(int take) => (await repository.GetProductsAsync(take)).Select(ModelMapper.ToViewModel).ToList();
    public async Task<IReadOnlyList<ProductViewModel>> SearchProductsAsync(string phrase, int take) => (await repository.SearchProductsAsync(phrase, take)).Select(ModelMapper.ToViewModel).ToList();
}
