using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspNetCoreMvcWebSite.Data;
using AspNetCoreMvcWebSite.Models;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace AspNetCoreMvcWebSite.Controllers__useDefaultLayout
{
    public class AIImageController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHostingEnvironment _hostingEnv;

        public AIImageController(ApplicationDbContext context, IHostingEnvironment hostingEnv)
        {
            _context = context;
            _hostingEnv = hostingEnv;
        }

        // GET: AIImage
        public async Task<IActionResult> Index()
        {
            return View(await _context.AIImage.ToListAsync());
        }

        // GET: AIImage/Details/5
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aIImage = await _context.AIImage
                .FirstOrDefaultAsync(m => m.Id == id);
            if (aIImage == null)
            {
                return NotFound();
            }

            return View(aIImage);
        }

        // GET: AIImage/Create
        [Authorize]
        public IActionResult Create()
        {
            return View(new AIImage { UploadDate = DateTime.Now });
        }

        // POST: AIImage/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Prompt,ImageGenerator")] AIImage aIImage, UploadFile uploadFile)
        {
            // Server-side fields: never trust the posted values
            ModelState.Remove(nameof(AIImage.Filename));
            ModelState.Remove(nameof(AIImage.UploadDate));
            aIImage.UploadDate = DateTime.Now;

            if (uploadFile.File == null)
            {
                ModelState.AddModelError("File", "Please choose an image file.");
            }

            if (ModelState.IsValid)
            {
                aIImage.Filename = await SaveUploadAsync(uploadFile.File!);
                _context.Add(aIImage);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Image uploaded successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(aIImage);
        }

        // GET: AIImage/Edit/5
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aIImage = await _context.AIImage.FindAsync(id);
            if (aIImage == null)
            {
                return NotFound();
            }
            return View(aIImage);
        }

        // POST: AIImage/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Prompt,ImageGenerator")] AIImage aIImage, UploadFile uploadFile)
        {
            if (id != aIImage.Id)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(AIImage.Filename));
            ModelState.Remove(nameof(AIImage.UploadDate));

            var existing = await _context.AIImage.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    existing.Prompt = aIImage.Prompt;
                    existing.ImageGenerator = aIImage.ImageGenerator;
                    if (uploadFile.File != null)
                    {
                        var oldFilename = existing.Filename;
                        existing.Filename = await SaveUploadAsync(uploadFile.File);
                        await _context.SaveChangesAsync();
                        DeleteUploadIfUnused(oldFilename);
                    }
                    existing.UploadDate = DateTime.Now;
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Image updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AIImageExists(aIImage.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            aIImage.Filename = existing.Filename;
            aIImage.UploadDate = existing.UploadDate;
            aIImage.Like = existing.Like;
            return View(aIImage);
        }

        private async Task<string> SaveUploadAsync(IFormFile file)
        {
            // unique name so uploads with the same original name don't overwrite each other
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(_hostingEnv.WebRootPath, "uploads", fileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return fileName;
        }

        // removes a file from wwwroot/uploads once no image record uses it any more
        private void DeleteUploadIfUnused(string fileName)
        {
            if (string.IsNullOrEmpty(fileName) || _context.AIImage.Any(e => e.Filename == fileName))
            {
                return;
            }
            var filePath = Path.Combine(_hostingEnv.WebRootPath, "uploads", Path.GetFileName(fileName));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        // GET: AIImage/IncreaseLike/5
        [Authorize]
        public async Task<IActionResult> IncreaseLike(int id, string? returnUrl)
        {
            var aIImage = await _context.AIImage.FindAsync(id);
            if (aIImage == null)
            {
                return NotFound();
            }

            aIImage.Like++;
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }
            return Redirect(Url.Action(nameof(Index)) + "#image-" + id);
        }

        // GET: AIImage/Delete/5
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aIImage = await _context.AIImage
                .FirstOrDefaultAsync(m => m.Id == id);
            if (aIImage == null)
            {
                return NotFound();
            }

            return View(aIImage);
        }

        // POST: AIImage/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var aIImage = await _context.AIImage.FindAsync(id);
            if (aIImage != null)
            {
                _context.AIImage.Remove(aIImage);
                await _context.SaveChangesAsync();
                DeleteUploadIfUnused(aIImage.Filename);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool AIImageExists(int id)
        {
            return _context.AIImage.Any(e => e.Id == id);
        }
    }
}
