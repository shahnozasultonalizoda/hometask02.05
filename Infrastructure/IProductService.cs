using Domain;

namespace Infrastructure;

public interface IProductService
{
    public Task AddProductAsync(Product product);
    public Task<List<Product>> GetProductsAsync();
    public Task DeleteProductAsync(int id);
    public Task UpdateProductAsync(Product product);
}
