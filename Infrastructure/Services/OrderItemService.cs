using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class OrderItemService : IOrderItemService
{
    private string connectionString = @"
    Host=localhost;
    Port=5432;
    Username=postgres;
    Database=shop_db;
    Password=Ismoil10";

    public List<OrderItem> GetAll()
    {
        List<OrderItem> orderItems = new();
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = "SELECT * FROM OrderItems";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                OrderItem orderItem = new OrderItem
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                    OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount"))
                };
                orderItems.Add(orderItem);
            }
            return orderItems;
        }
    }

    public OrderItem? GetById(int id)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            SELECT * FROM OrderItems
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                OrderItem orderItem = new OrderItem
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                    OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount"))
                };
                return orderItem;
            }
            return null;
        }
    }

    public void AddOrderItem(OrderItem orderItem)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            INSERT INTO OrderItems (ProductId, OrderId, Quantity, Amount)
            VALUES (@productId, @orderId, @quantity, @amount)";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("productId", orderItem.ProductId);
            command.Parameters.AddWithValue("orderId", orderItem.OrderId);
            command.Parameters.AddWithValue("quantity", orderItem.Quantity);
            command.Parameters.AddWithValue("amount", orderItem.Amount);

            command.ExecuteNonQuery();
        }
    }

    public void UpdateOrderItem(OrderItem orderItem)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            UPDATE OrderItems SET
            ProductId=@productId,
            OrderId=@orderId,
            Quantity=@quantity,
            Amount=@amount
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("productId", orderItem.ProductId);
            command.Parameters.AddWithValue("orderId", orderItem.OrderId);
            command.Parameters.AddWithValue("quantity", orderItem.Quantity);
            command.Parameters.AddWithValue("amount", orderItem.Amount);
            command.Parameters.AddWithValue("id", orderItem.Id);

            command.ExecuteNonQuery();
        }
    }

    public void DeleteOrderItem(int id)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            DELETE FROM OrderItems
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);

            command.ExecuteNonQuery();
        }
    }
}
