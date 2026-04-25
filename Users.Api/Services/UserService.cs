using Users.Api.Repositories.Interfaces;
using Users.Api.Services.Interfaces;
using Z_Shared.Mappers;
using Z_Shared.ViewModels;

namespace Users.Api.Services;

public class UserService(IUserRepository repository) : IUserService
{
    public async Task<IReadOnlyList<UserViewModel>> GetUsersAsync(int take) =>
        (await repository.GetUsersAsync(take)).Select(ModelMapper.ToViewModel).ToList();

    public async Task<UserViewModel?> GetUserAsync(int id)
    {
        var user = await repository.GetUserAsync(id);
        return user is null ? null : ModelMapper.ToViewModel(user);
    }
}
