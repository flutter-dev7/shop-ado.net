using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IUserService
{
    List<User> GetAll();
    User? GetById(int id);
    void AddUser(User user);
    void UpdateUser(User user);
    void DeleteUser(int id);
}
