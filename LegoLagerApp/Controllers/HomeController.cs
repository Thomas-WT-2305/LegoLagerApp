using System.Diagnostics;
using LegoLagerApp.Data;
using LegoLagerApp.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using LegoLagerApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LegoLagerApp.Controllers;

public enum StockFilter
{
    All,
    InStock,
    OutOfStock
}

public class HomeController : Controller
{
    private readonly LegoLagerContext _context;
    private readonly IWebHostEnvironment _env;

    public HomeController(LegoLagerContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index(
        string search,
        string category,
        decimal? minPrice,
        decimal? maxPrice,
        StockFilter? stockFilter)
    {
        var productsQuery = _context.Products.AsQueryable();

        if (!string.IsNullOrEmpty(search))
            productsQuery = productsQuery
                .Where(p => p.Name.Contains(search)
                            || p.Description.Contains(search));
        if (minPrice.HasValue)
            productsQuery = productsQuery
                .Where(p => p.Price >= minPrice.Value);
        if (maxPrice.HasValue)
            productsQuery = productsQuery
                .Where(p => p.Price <= maxPrice.Value);
        if (stockFilter is StockFilter.InStock)
            productsQuery = productsQuery
                .Where(p => p.Stock > 0);
        if (stockFilter is StockFilter.OutOfStock)
            productsQuery = productsQuery
                .Where(p => p.Stock == 0);
        if (!string.IsNullOrEmpty(category))
            productsQuery = productsQuery
                .Where(p => p.Category == category);


        var products = await productsQuery.ToListAsync();

        var categories = await _context.Products.Select(p => p.Category).Distinct().ToListAsync();

        var searchViewModel = new SearchViewModel
        {
            Categories = categories,
            Products = products,
        };

        return View(searchViewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public IActionResult NewProduct()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> NewProduct(
        string name,
        string description,
        decimal price,
        string category,
        IFormFile? productImage
    )
    {
        //BildUpload
        var relativeImagePath = "";

        if (productImage is { Length: > 0 })
        {
            relativeImagePath = Path.Combine("images", productImage.FileName);
            var fullImagePath = Path.Combine(_env.WebRootPath, relativeImagePath);
            await using var filestream = System.IO.File.Create(fullImagePath);
            await productImage.CopyToAsync(filestream);
        }

        var newProduct = new Product
        {
            Name = name,
            Description = description,
            Price = price,
            Category = category,
            ImageUrl = relativeImagePath
        };

        _context.Products.Add(newProduct);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }


    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .Include(p => p.Orders)
            .Include(p => p.Sales)
            .FirstOrDefaultAsync(p => p.Id == id);
        return View(product);
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpPost]
    public async Task<IActionResult> NewPrice(int id, decimal newPrice)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
            return NotFound();

        product.Price = newPrice;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> ProductOrder(int id, int quantity, DateTime ordertOn)
    {
        var order = new Orders
        {
            ProductId = id,
            Quantity = quantity,
            OrdertOn = ordertOn,
            ShippedOn = null,
        };

        var rngPercentage = Random.Shared.Next(5, 11);
        var positiveOrNegative = Random.Shared.Next(0, 2);
        if (positiveOrNegative == 1) rngPercentage *= -1;

        var product = await _context.Products.FindAsync(id);
        if (product != null) order.UnitPrice = product.Price * (1 + (rngPercentage / 100m));

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> DeleteOrder(int orderId, int productId)
    {
        // await _context.Orders
        //     .Where(o => o.Id == orderId)
        //     .ExecuteDeleteAsync();

        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order.ShippedOn is null)
        {
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Details), new { id = productId });
    }

    public async Task<IActionResult> OrderDelivered(int orderId, int productId)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order is null) return NotFound();

        order.ShippedOn = DateTime.Now;
        var product = await _context.Products.FindAsync(productId);
        if (product is null) return NotFound();
        product.Stock += order.Quantity;
        
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = productId });
    }
}