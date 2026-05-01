using Dapper;
using Domain;
using Infrastructure.Data;

namespace Infrastructure;

public class ProductService : IProductService
{
    private readonly DataContext context = new();
    public async Task AddProductAsync(Product product)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var checkId = "select * from products where id = @id";
        var exists = await connection.QueryFirstOrDefaultAsync(checkId , new {product.Id});
        if(exists != null)
        {
            System.Console.WriteLine("etot product sushistvuet");
            return;
        }

        var sql = @"insert into products
                    (category_id , name , description , price , quantity)
                    values  (@categoryid , @name , @description , @price , @quantity)";
        await connection.ExecuteAsync(sql , product);
    }

    public async Task DeleteProductAsync(int id)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var checkId = "select * from products where id = @id";
        var exists = await connection.QueryFirstOrDefaultAsync(checkId , new {id});
        if(exists == null)
        {
            System.Console.WriteLine("etot product ne sushistvuet");
            return;
        }

        var sql = "delete from products where id = @id";
        await connection.ExecuteAsync(sql , new{id});


    }

    public async Task<List<Product>> GetProductsAsync()
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var sql = "select *  from products where id = @id";
        var res =  await connection.QueryAsync<Product>(sql);
        return res.ToList();
    }

    public async Task UpdateProductAsync(Product product)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var checkId = "select * from products where id = @id";
        var exists = await connection.QueryFirstOrDefaultAsync(checkId , new {product.Id});
        if(exists == null)
        {
            System.Console.WriteLine("etot product ne sushistvuet");
            return;
        }

        var sql = @"update products set
                    category_id = @categoryid,
                    name = @name,
                    description = @description,
                    price = @price ,
                    quantity = @quantity
                    where id = @id";
        await connection.ExecuteAsync(sql , product);
        
    }

}
