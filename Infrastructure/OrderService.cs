using Dapper;
using Domain;
using Infrastructure.Data;

namespace Infrastructure;

public class OrderService : IOrderService
{
    private readonly DataContext context = new();
    public async Task AddOrderAsync(Order order)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var sql = @"insert into orders (user_id , total_amount , status , Created_At , Delivered_At)
        values (@userid , @TotalAmount , @status , @CreatedAt , @DeliveredAt)";

        await connection.ExecuteAsync(sql , order);
        System.Console.WriteLine("order uspeshno dobavleno !");

    }

    public async Task DeleteOrderAsync(int id)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();


        var checkid = "select * from orders where id = @id";
        var exists = await connection.QueryFirstOrDefaultAsync(checkid , new {id});
        if(exists == null)
        {
            System.Console.WriteLine("etot order ne sushistvuet proverte svoi dannie yesho raz!");
            return;
        }

        var sql = "delete from orders where id = @id";
        await connection.ExecuteAsync(sql , new {id});
        System.Console.WriteLine("uspeshno udaleno !");



    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var sql = "select * from orders";
        var res = await connection.QueryAsync<Order>(sql);
        return  res.ToList();
       
    }

    public async Task UpdateOrderAsync(Order order)
    {
        using var connection = context.GetConnection();
        await connection.OpenAsync();

        var checkid = "select * from orders where id = @id";
        var exists = await connection.QueryFirstOrDefaultAsync(checkid , new {order.Id});
        if(exists == null)
        {
            System.Console.WriteLine("etot order ne sushistvuet proverte svoi dannie yesho raz!");
            return;
        }


        var sql = @"update orders set
                    user_id = @userid,
                    total_amount = @totalamount,
                    status = @status,
                    created_at = @createdat,
                    delivered_at =  @deliveredat 
                    where id = @id  ";
        await connection.ExecuteAsync(sql ,order);
    }

}
