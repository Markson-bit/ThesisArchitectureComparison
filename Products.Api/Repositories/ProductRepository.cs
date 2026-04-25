using Microsoft.EntityFrameworkCore;
using Products.Api.Repositories.Interfaces;
using Z_Shared.Data;
using Z_Shared.Entities;
namespace Products.Api.Repositories;
public class ProductRepository(ThesisDbContext dbContext) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetProductsAsync(int take) => await dbContext.Products.AsNoTracking().Include(x => x.Category).OrderBy(x => x.Id).Take(take).ToListAsync();
    public async Task<IReadOnlyList<Product>> SearchProductsAsync(string phrase, int take) => await dbContext.Products.AsNoTracking().Include(x => x.Category).Where(x => x.Name.ToLower().Contains(phrase.ToLower())).OrderBy(x => x.Id).Take(take).ToListAsync();
}
