using CloudPOEPart2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class CustomerController : Controller
{
    private readonly ApplicationDbContext _context;

    public CustomerController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _context.CustomerProfiles.ToListAsync();
        return View(customers);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CustomerProfile profile)
    {
        profile.CustomerId = Guid.NewGuid().ToString();
        _context.CustomerProfiles.Add(profile);
        await _context.SaveChangesAsync();

        TempData["Message"] = "Customer added successfully!";
        return RedirectToAction("Index");
    }
}
