using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IOrderService
{
    List<Order> GetAll();
    Order? GetById(int id);
    void AddOrder(Order order);
    void UpdateOrder(Order order);
    void DeleteOrder(int id);
}
