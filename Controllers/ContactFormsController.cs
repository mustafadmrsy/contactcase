using ContactCase.Domain.Entities;
using ContactCase.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContactCase.Controllers;

public class ContactFormsController(ApplicationDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Create()
    {
        // Tek sayfa: formu çiziyoruz.
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ContactForm model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Kaydı persist edip teşekkür sayfasına yönlendiriyoruz.
        db.ContactForms.Add(model);
        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Success));
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Kayıtları ters kronolojik sırada listeliyoruz (opsiyonel liste ekranı).
        var items = await db.ContactForms
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        // Basit silme: hard delete.
        var entity = await db.ContactForms.FindAsync(id);
        if (entity != null)
        {
            db.ContactForms.Remove(entity);
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Success()
    {
        return View();
    }
}
