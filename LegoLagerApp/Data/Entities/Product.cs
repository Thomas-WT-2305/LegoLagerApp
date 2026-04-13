using System.ComponentModel;

namespace LegoLagerApp.Data.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Category { get; set; } = "";
    public string ImageUrl { get; set; } = "";

    public List<Orders> Orders { get; set; } = [];
    public List<Sales> Sales { get; set; } = [];
}