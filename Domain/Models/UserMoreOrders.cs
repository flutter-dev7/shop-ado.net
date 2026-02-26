using System;

namespace Domain.Models;

public class UserMoreOrders
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int OrdersCount { get; set; }
}
