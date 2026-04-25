using Z_Shared.Entities;
namespace Products.Api.Repositories.Interfaces;
public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetProductsAsync(int take);
    Task<IReadOnlyList<Product>> SearchProductsAsync(string phrase, int take);
}
