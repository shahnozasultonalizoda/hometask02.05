using Domain;

namespace Infrastructure;

public interface IUserService
{
    public Task AddUserAsync (User user);
    public Task<List<User>> GetUsersAsync();
    public Task DeleteUserAsync (int id);
    public Task UpdateUserAsync (User user);
}
