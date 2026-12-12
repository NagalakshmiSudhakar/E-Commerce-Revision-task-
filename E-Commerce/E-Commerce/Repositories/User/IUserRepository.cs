using UserModel = ECommerce.API.Models.User;

namespace ECommerce.API.Repositories.User;

public interface IUserRepository
{
    Task<UserModel?> GetByEmailAsync(string email);

    Task<UserModel> CreateAsync(UserModel user);

    Task UpdateAsync(UserModel user);
}