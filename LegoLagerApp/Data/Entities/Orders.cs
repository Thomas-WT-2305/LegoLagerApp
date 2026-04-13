namespace LegoLagerApp.Data.Entities;

public class Orders
{
    public int Id { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public DateTime OrdertOn { get; set; }
    public DateTime? ShippedOn { get; set; }
    
    
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
}