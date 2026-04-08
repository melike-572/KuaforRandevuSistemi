using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("admin") != "true")
        {
            return RedirectToAction("Login");
        }

        var liste = _context.Randevular.ToList();
        return View(liste);
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        if (username == "admin" && password == "1234")
        {
            HttpContext.Session.SetString("admin", "true");
            return RedirectToAction("Index");
        }

        ViewBag.Hata = "Hatalı giriş!";
        return View();
    }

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