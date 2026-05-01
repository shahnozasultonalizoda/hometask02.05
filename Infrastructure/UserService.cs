using Dapper;
using Domain;
using Infrastructure.Data;

namespace Infrastructure;

public class UserService : IUserService
{
    private readonly DataContext context = new();
    public async Task AddUserAsync(User user)
    {
       using var connection = context.GetConnection();
       await connection.OpenAsync();

        if (string.IsNullOrWhiteSpace(user.FullName))
        {
            System.Console.WriteLine("User is requared");
        }

        var checkid = "select * from users where id = @id";
        var exists = await connection.QueryFirstOrDefaultAsync(checkid , new {user.Id});
        if(exists != null)
        {
            System.Console.WriteLine("etot user uje est");
            return;
        }

        var sql = @"insert into users (fullname , email , phone , address)
                    values (@fullname , @email , @phone , @address)";
        await connection.ExecuteAsync(sql , user);
        System.Console.WriteLine("uspeshno dobavleno !");
    }

    public async Task DeleteUserAsync(int id)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var checkid = "select * from users where id = @id";
        var exists = await connection.QueryFirstOrDefaultAsync(checkid , new {id});
        if(exists == null)
        {
            System.Console.WriteLine("etot user ne sushestvuet");
            return;
        }

        var sql = "delete from users where id = @id";
        await connection.ExecuteAsync(sql , new{id});
        System.Console.WriteLine("udaleno !");
        
    }

    public async Task<List<User>> GetUsersAsync()
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var sql = "select * from users";
        var res = await connection.QueryAsync<User>(sql);
        return res.ToList();        
    }

    public async Task UpdateUserAsync(User user)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var checkid = "select * from users where id = @id";
        var exists = await connection.QueryFirstOrDefaultAsync(checkid , new {user.Id});
        if(exists == null)
        {
            System.Console.WriteLine("etot user ne sushestvuet");
            return;
        }

        var sql = @"update users set
                        FullName = @FullName,
                        Email = @Email,
                        Phone = @Phone,
                        Address = @Address
                        where id = @id";

        await connection.ExecuteAsync(sql , user);
        System.Console.WriteLine("uspeshno obnovleno !");
    }

}
