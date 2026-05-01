using Domain;

namespace Infrastructure;

public interface IOrderItemService
{
    public Task AddOrderItemAsync(OrderItem orderItem);
    public Task<List<OrderItem>> GetOrderItemAsync();
    public Task DeleteOrderItemAsync(int id);
    public Task UpdateOrderItemAsync(OrderItem orderItem);
}
