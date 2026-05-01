using Dapper;
using Domain;
using Infrastructure.Data;

namespace Infrastructure;

public class CategorieService : ICategorieService
{
    private readonly DataContext context = new();
    public async Task AddCategorieAsync(Categorie categorie)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        if (string.IsNullOrWhiteSpace(categorie.Name))
        {
            System.Console.WriteLine("Categorie is requared");
        }

        var checkid = "select * from categories where id = @id";
        var exists = await connection.QueryFirstOrDefaultAsync(checkid , new{categorie.Id});
        if(exists != null)
        {
            System.Console.WriteLine("User uje sushstvuet");
        }

        var sql = @"insert into categories (name , isActive)
                values (@name , @isActive)";
        await connection.ExecuteAsync(sql , categorie);
    }

    public async Task DeleteCategorieAsync(int id)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var checkId = "select * from categories where id = @id";
        var exists = await connection.QueryFirstOrDefaultAsync(checkId , new{id});
        if(exists == null)
        {
            System.Console.WriteLine("Categorie ne sushistvuet");
        }

        var sql = "delete from categories where id = @id";
        connection.Execute(sql , new{id});
    }

    public async Task<List<Categorie>> GetCategoriesAsync()
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var sql = "select * from categories ";
        var res = connection.Query<Categorie>(sql);
        return res.ToList();
    }

    public async Task UpdateCategorieAsync(Categorie categorie)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var checkid = "select * from categories where id = @id";
        var exists = await connection.QueryFirstOrDefaultAsync(checkid , new{categorie.Id});
        if(exists == null)
        {
            System.Console.WriteLine("User ne sushstvuet");
        }

        var sql = @"update categories set
                    name = @name,
                    isActive = @isActive
                    where id = @id ";
        await connection.ExecuteAsync(sql , categorie);
    }

}
