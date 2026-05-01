using Domain;
using Infrastructure;

var ctservice = new CategorieService();

// var categorie = new Categorie
// {
//     Id = 11,
//     Name = "dksnkj",
//     IsActive = false
// };

// await ctservice.UpdateCategorieAsync(categorie);

// var list = await ctservice.GetCategoriesAsync();

// foreach (var item in list)
// {
//     System.Console.WriteLine($"{item.Id} | {item.Name} | {item.IsActive}");
// }

// await ctservice.DeleteCategorieAsync(11);

var pdservice = new ProductService();

// var product = new Product
// {
//     Id = 11,
//     CategoryId  = 1,
//     Name = "dskm",
//     Description = "ksdjcn",
//     Price = 8372,
//     Quantity = 11
// };

// await pdservice.UpdateProductAsync(product);

// var list = await pdservice.GetProductsAsync();
// foreach (var item in list)
// {
//     System.Console.WriteLine($"{item.Id} | {item.CategoryId} | {item.Name}");
// }

// await pdservice.DeleteProductAsync(11);

var userservice = new UserService();

// var userr = new User
// {
//     Id = 11,
//     FullName = "dkjcn",
//     Email = "dkjsnvjfdvbbehrjge",
//     Phone = "111111111111",
//     Address = "dkjnfjs n328742"
// };

// await userservice.UpdateUserAsync(userr);

// var list = await userservice.GetUsersAsync();
// foreach (var item in list)
// {
//     System.Console.WriteLine($"{item.Id} | {item.FullName} {item.Phone}");
// }

// await userservice.DeleteUserAsync(11);

var orderservice = new OrderService();

// var orderr = new Order
// {
//     Id = 11,
//     UserId = 4,
//     TotalAmount = 100,
//     Status = 2,
//     CreatedAt = new DateTime(2026,04,30),
//     DeliveredAt =  DateTime.Now
// };

// await orderservice.UpdateOrderAsync(orderr);

// var list = await orderservice.GetOrdersAsync();

// foreach (var item in list)
// {
//     System.Console.WriteLine($"{item.Id} | {item.UserId} | {item.Status} | {item.TotalAmount}");
// }

// await orderservice.DeleteOrderAsync(11);

// foreach (var item in list)
// {
//     System.Console.WriteLine($"{item.Id} | {item.UserId} | {item.Status} | {item.TotalAmount}");
// }

var oriservece = new OrderItemService();



var list = await  oriservece.GetOrderItemAsync();

foreach (var item in list)
{
    System.Console.WriteLine($"{item.Id} {item.ProductId} | {item.OrderId} | {item.Quantity} | {item.Amount}");
}

