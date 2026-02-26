using System;

namespace Domain.Models;

public class CategoryMoreRevenue
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
}
