using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class OrderService : IOrderService
{
    private string connectionString = @"
    Host=localhost;
    Port=5432;
    Username=postgres;
    Database=shop_db;
    Password=Ismoil10";

    public List<Order> GetAll()
    {
        List<Order> orders = new();
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = "SELECT * FROM Orders";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Order order = new Order
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                    TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                    Status = reader.GetInt32(reader.GetOrdinal("Status")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    DeliveredAt = reader.GetDateTime(reader.GetOrdinal("DeliveredAt"))
                };
                orders.Add(order);
            }
            return orders;
        }
    }

    public Order? GetById(int id)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            SELECT * FROM Orders
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Order order = new Order
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                    TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                    Status = reader.GetInt32(reader.GetOrdinal("Status")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    DeliveredAt = reader.GetDateTime(reader.GetOrdinal("DeliveredAt"))
                };
                return order;
            }
            return null;
        }
    }

    public decimal GetTotalRevenue()
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"SELECT SUM(TotalAmount) FROM Orders";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteScalar();

            return Convert.ToDecimal(reader);
        }
    }

    public void AddOrder(Order order)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            INSERT INTO Orders (UserId, TotalAmount, Status, CreatedAt, DeliveredAt)
            VALUES (@userId, @totalAmount, @status, @createdAt, @deliveredAt)";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("userId", order.UserId);
            command.Parameters.AddWithValue("totalAmount", order.TotalAmount);
            command.Parameters.AddWithValue("status", order.Status);
            command.Parameters.AddWithValue("createdAt", order.CreatedAt);
            command.Parameters.AddWithValue("deliveredAt", order.DeliveredAt);

            command.ExecuteNonQuery();
        }
    }

    public void UpdateOrder(Order order)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            UPDATE Orders SET
            UserId=@userId,
            TotalAmount=@totalAmount,
            Status=@status,
            CreatedAt=@createdAt,
            DeliveredAt=@deliveredAt
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("userId", order.UserId);
            command.Parameters.AddWithValue("totalAmount", order.TotalAmount);
            command.Parameters.AddWithValue("status", order.Status);
            command.Parameters.AddWithValue("createdAt", order.CreatedAt);
            command.Parameters.AddWithValue("deliveredAt", order.DeliveredAt);
            command.Parameters.AddWithValue("id", order.Id);

            command.ExecuteNonQuery();
        }
    }

    public void DeleteOrder(int id)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            DELETE FROM Orders
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);

            command.ExecuteNonQuery();
        }
    }
}
