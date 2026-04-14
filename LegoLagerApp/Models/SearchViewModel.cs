using LegoLagerApp.Controllers;
using LegoLagerApp.Data.Entities;

namespace LegoLagerApp.Models;

public class SearchViewModel
{ public List<Product> Products { get; set; } = [];
    public List<string> Categories { get; set; } = new List<string>();  
}