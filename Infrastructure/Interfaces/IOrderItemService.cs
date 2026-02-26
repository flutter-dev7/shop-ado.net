using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IOrderItemService
{
    List<OrderItem> GetAll();
    OrderItem? GetById(int id);
    void AddOrderItem(OrderItem orderItem);
    void UpdateOrderItem(OrderItem orderItem);
    void DeleteOrderItem(int id);
}
