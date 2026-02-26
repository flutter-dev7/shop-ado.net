using System;
using Domain.Entities;
using Domain.Models;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class UserService : IUserService
{
    private string connectionString = @"
    Host=localhost;
    Port=5432;
    Username=postgres;
    Database=shop_db;
    Password=Ismoil10";

    public List<User> GetAll()
    {
        List<User> users = new();
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = "SELECT * FROM Users";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                User user = new User
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    Phone = reader.GetString(reader.GetOrdinal("Phone")),
                    Address = reader.GetString(reader.GetOrdinal("Address"))
                };
                users.Add(user);
            }
            return users;
        }
    }

    public User? GetById(int id)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            SELECT * FROM Users
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);
            var reader = command.ExecuteReader();
            if (reader.Read())
            {
                User user = new User
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    Phone = reader.GetString(reader.GetOrdinal("Phone")),
                    Address = reader.GetString(reader.GetOrdinal("Address"))
                };
                return user;
            }
            return null;
        }
    }

    public List<UserMoreOrders> GetUserMoreOrders()
    {
        List<UserMoreOrders> users = new();
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            SELECT u.Id, u.FullName, COUNT(o.Userid) AS orders_count
            FROM Orders AS o
            JOIN Users AS u ON o.UserId = u.Id
            GROUP BY u.Id, u.FullName
            ORDER BY orders_count DESC";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                UserMoreOrders userMoreOrders = new UserMoreOrders
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    OrdersCount = reader.GetInt32(2)
                };
                users.Add(userMoreOrders);
            }
            return users;
        }
    }

    public void AddUser(User user)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            INSERT INTO Users (FullName, Email, Phone, Address)
            VALUES (@fullname, @email, @phone, @address)";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("fullname", user.FullName);
            command.Parameters.AddWithValue("email", user.Email);
            command.Parameters.AddWithValue("phone", user.Phone);
            command.Parameters.AddWithValue("address", user.Address);

            command.ExecuteNonQuery();
        }
    }

    public void UpdateUser(User user)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            UPDATE Users SET
            FullName=@fullname,
            Email=@email,
            Phone=@phone,
            Address=@address
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("fullname", user.FullName);
            command.Parameters.AddWithValue("email", user.Email);
            command.Parameters.AddWithValue("phone", user.Phone);
            command.Parameters.AddWithValue("address", user.Address);
            command.Parameters.AddWithValue("id", user.Id);

            command.ExecuteNonQuery();
        }
    }

    public void DeleteUser(int id)
    {
        using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            DELETE FROM Users
            WHERE Id = @id";

            NpgsqlCommand command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);

            command.ExecuteNonQuery();
        }
    }

}
