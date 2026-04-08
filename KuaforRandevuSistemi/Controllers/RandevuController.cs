using KuaforRandevuSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class RandevuController : Controller
{
    private readonly AppDbContext _context;

    // 🔹 Constructor (VERİTABANI BAĞLANTISI)
    public RandevuController(AppDbContext context)
    {
        _context = context;
    }

    // 🔹 Randevuları Listele
    public IActionResult Index()
    {
        var liste = _context.Randevular.ToList();
        return View(liste);
    }

    // 🔹 Randevu Ekle (GET)
    public IActionResult Ekle()
    {
        return View();
    }

    // 🔹 Randevu Ekle (POST)
    [HttpPost]
    public IActionResult Ekle(Randevu r)
    {
        if (ModelState.IsValid)
        {
            _context.Randevular.Add(r);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(r);
    }

    // 🔹 Randevu Sil
    public IActionResult Sil(int id)
    {
        var r = _context.Randevular.Find(id);

        if (r != null)
        {
            _context.Randevular.Remove(r);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}
