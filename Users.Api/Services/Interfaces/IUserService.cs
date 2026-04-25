using Z_Shared.ViewModels;

namespace Users.Api.Services.Interfaces;

public interface IUserService
{
    Task<IReadOnlyList<UserViewModel>> GetUsersAsync(int take);
    Task<UserViewModel?> GetUserAsync(int id);
}
