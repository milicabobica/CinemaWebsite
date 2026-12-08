using Microsoft.Extensions.Localization;
using CinemaWebsite.Data;
using CinemaWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaWebsite.Controllers;

[Authorize(Roles = "Admin")]
public class ContactMessagesController(ApplicationDbContext context, IStringLocalizer<SharedResource> messages) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await context.ContactMessages.AsNoTracking().OrderByDescending(c => c.SentAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await context.ContactMessages.FirstOrDefaultAsync(c => c.Id == id);
        return item is null ? NotFound() : View(item);
    }

    [AllowAnonymous]
    public IActionResult Create() => View(new ContactMessage());

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ContactMessage item)
    {
        if (!ModelState.IsValid) return View(item);

        item.Id = 0;
        item.IsRead = false;
        item.SentAt = DateTime.UtcNow;
        context.ContactMessages.Add(item);
        await context.SaveChangesAsync();
        TempData["ContactSubmitted"] = messages["Your message has been sent."].Value;
        return RedirectToAction(nameof(Create));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var item = await context.ContactMessages.FindAsync(id);
        if (item is null) return NotFound();
        item.IsRead = true;
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.ContactMessages.FirstOrDefaultAsync(c => c.Id == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await context.ContactMessages.FindAsync(id);
        if (item is null) return NotFound();
        context.ContactMessages.Remove(item);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
