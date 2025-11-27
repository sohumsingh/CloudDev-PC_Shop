using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class BlobController : Controller
{
    private readonly ApplicationDbContext _context;

    public BlobController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file != null && file.Length > 0)
        {
            var fileRecord = new FileRecord
            {
                Name = file.FileName,
                ContentType = file.ContentType,
                Data = new byte[file.Length]
            };
            using (var stream = file.OpenReadStream())
            {
                await stream.ReadAsync(fileRecord.Data, 0, (int)file.Length);
            }
            _context.Files.Add(fileRecord);
            await _context.SaveChangesAsync();

            TempData["Message"] = "File uploaded successfully.";
        }
        else
        {
            TempData["Error"] = "No file selected.";
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> List()
    {
        var files = await _context.Files.ToListAsync();
        return View(files);
    }
}
