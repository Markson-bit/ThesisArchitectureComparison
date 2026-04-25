using Microsoft.EntityFrameworkCore;
using Users.Api.Repositories.Interfaces;
using Z_Shared.Data;
using Z_Shared.Entities;

namespace Users.Api.Repositories;

public class UserRepository(ThesisDbContext dbContext) : IUserRepository
{
    public async Task<IReadOnlyList<AppUser>> GetUsersAsync(int take) =>
        await dbContext.Users.AsNoTracking()
            .Include(x => x.Addresses)
            .OrderBy(x => x.Id)
            .Take(take)
            .AsSplitQuery()
            .ToListAsync();

    public async Task<AppUser?> GetUserAsync(int id) =>
        await dbContext.Users.AsNoTracking()
            .Include(x => x.Addresses)
            .FirstOrDefaultAsync(x => x.Id == id);
}
