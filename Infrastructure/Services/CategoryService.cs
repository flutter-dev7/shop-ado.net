using System;
using Domain.Entities;
using Domain.Models;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private string connectionString = @"
    Host=localhost;
    Port=5432;
    Username=postgres;
    Database=shop_db;
    Password=Ismoil10";

    public List<Category> GetAll()
    {
        List<Category> categories = new();
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = "SELECT * FROM Categories";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Category category = new Category
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                };
                categories.Add(category);
            }
            return categories;
        }
    }

    public Category? GetById(int id)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            SELECT * FROM Categories
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            var reader = command.ExecuteReader();

            if (reader.Read())
            {
                Category category = new Category
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                };
                return category;
            }
            return null;
        }
    }

    public List<CategoryMoreRevenue> GetCategoryMoreRevenues()
    {
        List<CategoryMoreRevenue> categories = new();
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            SELECT c.Id, c.Name, SUM(oi.Amount) AS revenue
            FROM OrderItems AS oi
            JOIN Products AS p ON oi.ProductId = p.Id
            JOIN Categories AS c ON p.CategoryId = c.Id
            GROUP BY c.Id, c.Name
            ORDER BY revenue";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                CategoryMoreRevenue categoryMoreRevenue = new CategoryMoreRevenue
                {
                    CategoryId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Revenue = reader.GetDecimal(2)
                };
                categories.Add(categoryMoreRevenue);
            }
            return categories;
        }
    }

    public void AddCategory(Category category)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            INSERT INTO Categories (Name, IsActive)
            VALUES (@name, @isActive)";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("name", category.Name);
            command.Parameters.AddWithValue("isActive", category.IsActive);

            command.ExecuteNonQuery();
        }
    }

    public void UpdateCategory(Category category)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            UPDATE Categories SET
            Name=@name,
            IsActive=@isActive
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("name", category.Name);
            command.Parameters.AddWithValue("isActive", category.IsActive);
            command.Parameters.AddWithValue("id", category.Id);

            command.ExecuteNonQuery();
        }
    }

    public void DeleteCategory(int id)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            DELETE FROM Categories
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);

            command.ExecuteNonQuery();
        }
    }
}
