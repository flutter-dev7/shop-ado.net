using Domain.Entities;
using Domain.Models;
using Infrastructure.Services;

var userService = new UserService();
var productService = new ProductService();
var orderService = new OrderService();
var orderItemService = new OrderItemService();
var categoryService = new CategoryService();

while (true)
{
    System.Console.WriteLine();
    System.Console.WriteLine("1. Top Five Sold Products");
    System.Console.WriteLine("2. Total Revenue");
    System.Console.WriteLine("3. Users With More Orders Count");
    System.Console.WriteLine("4. Category With More Revenue");
    System.Console.WriteLine("5. Products With Small Quantity Count");
    System.Console.WriteLine();

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            GetTopFiveProducts();
            break;
        case "2":
            GetTotalRevenue();
            break;
        case "3":
            GetUserMoreOrders();
            break;
        case "4":
            GetCategoryMoreRevenues();
            break;
        case "5":
            GetProductsWithSmallQuantity();
            break;
        default:
            break;
    }
}

void GetTopFiveProducts()
{
    List<TopProduct> topProducts = productService.GetTopFiveProducts();
    foreach (var item in topProducts)
    {
        System.Console.WriteLine($"ProductId: {item.Id}, Name: {item.Name}, TotalSold: {item.TotalSold}");
    }
}

void GetTotalRevenue()
{
    decimal totalRevenue = orderService.GetTotalRevenue();
    Console.Write($"Total Revenue: {totalRevenue}");
}

void GetUserMoreOrders()
{
    List<UserMoreOrders> users = userService.GetUserMoreOrders();
    foreach (var item in users)
    {
        System.Console.WriteLine($"UserId: {item.Id}, FullName: {item.FullName}, Orders Count: {item.OrdersCount}");
    }
}

void GetCategoryMoreRevenues()
{
    List<CategoryMoreRevenue> categories = categoryService.GetCategoryMoreRevenues();
    foreach (var item in categories)
    {
        System.Console.WriteLine($"CategoryId: {item.CategoryId}, Name: {item.Name}, Revenue: {item.Revenue}");
    }
}

void GetProductsWithSmallQuantity()
{
    List<Product> products = productService.GetProductsWithSmallQuantity();
    foreach (var item in products)
    {
        System.Console.WriteLine($"ProductId: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}");
    }
}