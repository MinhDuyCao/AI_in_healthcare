using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspNetCoreMvcWebSite.Data;
using AspNetCoreMvcWebSite.Models;

namespace AspNetCoreMvcWebSite.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // newest uploads first, shown in the gallery at the bottom of the page
        var images = await _context.AIImage
            .OrderByDescending(i => i.UploadDate)
            .Take(6)
            .ToListAsync();
        return View(images);
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Timeline()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
