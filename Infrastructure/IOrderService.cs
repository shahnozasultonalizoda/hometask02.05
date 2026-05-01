using Domain;

namespace Infrastructure;

public interface IOrderService
{
    public Task AddOrderAsync(Order order);
    public Task<List<Order>> GetOrdersAsync();
    public Task DeleteOrderAsync(int id);
    public Task UpdateOrderAsync(Order order);

}
