using Z_Shared.Entities;

namespace Users.Api.Repositories.Interfaces;

public interface IUserRepository
{
    Task<IReadOnlyList<AppUser>> GetUsersAsync(int take);
    Task<AppUser?> GetUserAsync(int id);
}
