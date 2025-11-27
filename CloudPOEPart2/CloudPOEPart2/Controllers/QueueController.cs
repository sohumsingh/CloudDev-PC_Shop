using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Collections.Generic;

public class QueueController : Controller
{
    private readonly ApplicationDbContext _context;

    public QueueController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Enqueue(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            ViewBag.ErrorMessage = "Message cannot be empty.";
            return View("Index");
        }

        var orderQueue = new OrderQueue { Message = message, Timestamp = DateTime.Now };
        _context.OrderQueues.Add(orderQueue);
        await _context.SaveChangesAsync();

        ViewBag.SuccessMessage = "Message enqueued successfully!";
        return View("Index");
    }

    public async Task<IActionResult> Dequeue()
    {
        var messages = await _context.OrderQueues.OrderBy(o => o.Timestamp).ToListAsync();
        if (messages.Any())
        {
            var oldestMessage = messages.First();
            _context.OrderQueues.Remove(oldestMessage);
            await _context.SaveChangesAsync();

            return View(new List<OrderQueue> { oldestMessage });
        }

        ViewBag.ErrorMessage = "No messages found.";
        return View();
    }
}
