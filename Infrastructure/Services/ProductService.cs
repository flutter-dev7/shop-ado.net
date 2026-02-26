using System;
using Domain.Entities;
using Domain.Models;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class ProductService : IProductService
{
    private string connectionString = @"
    Host=localhost;
    Port=5432;
    Username=postgres;
    Database=shop_db;
    Password=Ismoil10";

    public List<Product> GetAll()
    {
        List<Product> products = new();
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = "SELECT * FROM Products";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Product product = new Product
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"))
                };
                products.Add(product);
            }
            return products;
        }
    }

    public Product? GetById(int id)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            SELECT * FROM Products
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Product product = new Product
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"))
                };
                return product;
            }
            return null;
        }
    }

    public List<TopProduct> GetTopFiveProducts()
    {
        List<TopProduct> products = new();
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            SELECT p.Id, p.Name SUM(oi.Quantity) AS total_sold
            FROM OrderItems AS oi
            JOIN Orders AS o ON o.Id = oi.OrderId
            JOIN Products AS p ON oi.ProductId = p.Id
            GROUP BY p.Id, p.Name
            Order BY total_sold DESC
            LIMIT 5";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                TopProduct topProduct = new TopProduct
                {
                    Id = reader.GetInt32(reader.GetOrdinal("product_id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    TotalSold = reader.GetInt32(reader.GetOrdinal("total_sold"))
                };
                products.Add(topProduct);
            }
            return products;
        }
    }

    public List<Product> GetProductsWithSmallQuantity()
    {
        List<Product> products = new();
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            SELECT Id, Name, Quantity
            FROM Products
            WHERE Quantity <= 5
            ORDER BY Quantity DESC";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Product product = new Product
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"))
                };
                products.Add(product);
            }
        }
            return products;
    }

    public void AddProduct(Product product)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            INSERT INTO Products (CategoryId, Name, Description, Price, Quantity)
            VALUES (@categoryId, @name, @description, @price, @quantity)";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("categoryId", product.CategoryId);
            command.Parameters.AddWithValue("name", product.Name);
            command.Parameters.AddWithValue("description", product.Description);
            command.Parameters.AddWithValue("price", product.Price);
            command.Parameters.AddWithValue("quantity", product.Quantity);

            command.ExecuteNonQuery();
        }
    }

    public void UpdateProduct(Product product)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            UPDATE Products SET
            CategoryId=@categoryId,
            Name=@name,
            Description=@description,
            Price=@price,
            Quantity=@quantity
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("categoryId", product.CategoryId);
            command.Parameters.AddWithValue("name", product.Name);
            command.Parameters.AddWithValue("description", product.Description);
            command.Parameters.AddWithValue("price", product.Price);
            command.Parameters.AddWithValue("quantity", product.Quantity);
            command.Parameters.AddWithValue("id", product.Id);

            command.ExecuteNonQuery();
        }
    }

    public void DeleteProduct(int id)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            DELETE FROM Products
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);

            command.ExecuteNonQuery();
        }
    }
}
