using System;

namespace Domain.Models;

public class TopProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TotalSold { get; set; }
}
