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

        var products = await productsQuery.ToListAsync();

        return View(products);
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
        ) {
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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}