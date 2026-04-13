namespace LegoLagerApp.Data.Entities;

public class Sales
{
    public int Id { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public DateTime Soldon { get; set; }
    public string CompanyName { get; set; } = "";
    
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

}