using Dapper;
using Domain;
using Infrastructure.Data;

namespace Infrastructure;

public class OrderItemService : IOrderItemService
{
    private readonly DataContext context = new ();
    public async Task AddOrderItemAsync(OrderItem orderItem)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var sql = @"insert into orderiteams (Product_Id , Order_Id , Quantity , Amount)
                values (@ProductId , @OrderId , @Quantity , @Amount)";
        await connection.ExecuteAsync(sql , orderItem);
    }

    public async Task DeleteOrderItemAsync(int id)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var sql = "delete from orderiteams where id = @id";
        await connection.ExecuteAsync(sql , new{id});
        
    }

    public async Task<List<OrderItem>> GetOrderItemAsync()
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var sql = "select * from orderitems ";
        var res = await connection.QueryAsync<OrderItem>(sql);
        return res.ToList();
    }

    public async Task UpdateOrderItemAsync(OrderItem orderItem)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var sql = @"update orderiteam set
                    Product_Id = @ProductId,
                    Order_Id = @ OrderId,
                    Quantity = @Quantity,
                    Amount = @Amount";

        await connection.ExecuteAsync(sql , orderItem);
    }

}
