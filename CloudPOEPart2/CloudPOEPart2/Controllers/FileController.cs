using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;

public class FileController : Controller
{
    private readonly ApplicationDbContext _context;

    public FileController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var files = await _context.Files.ToListAsync();
        return View(files);
    }

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["ErrorMessage"] = "No document uploaded. Please select a file to upload.";
            return RedirectToAction("Index");
        }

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

        TempData["SuccessMessage"] = "Document successfully uploaded.";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Download(int id)
    {
        var fileRecord = await _context.Files.FindAsync(id);
        if (fileRecord == null) return NotFound();

        return File(fileRecord.Data, fileRecord.ContentType, fileRecord.Name);
    }
}
