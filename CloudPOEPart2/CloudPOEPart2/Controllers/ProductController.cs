using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CloudPOEPart2.Models;
using System.Threading.Tasks;
using System;

public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Display all products in the database
    public async Task<IActionResult> Index()
    {
        var products = await _context.Products.ToListAsync();
        return View(products);
    }

    // Create a new product and add it to the database
    [HttpPost]
    public async Task<IActionResult> Create(ProductInfo product)
    {
        // Generate a unique ProductId using a GUID
        product.ProductId = Guid.NewGuid().ToString();

        try
        {
            // Add the product to the SQL database
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Product added successfully!";
        }
        catch (Exception ex)
        {
            TempData["Message"] = $"Error adding product: {ex.Message}";
        }

        return RedirectToAction("Index");
    }
}
