using contract_claim_part2.ContractClaimSystem.Data;
using ContractClaimSystem.Data;
using ContractClaimSystem.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContractClaimSystem.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly long _maxFileSize;
        private readonly string[] _allowedExtensions;

        public ClaimsController(ApplicationDbContext context, IWebHostEnvironment environment, IConfiguration config)
        {
            _context = context;
            _environment = environment;
            _maxFileSize = config.GetValue<long>("FileUpload:MaxFileSize");
            _allowedExtensions = config.GetValue<string>("FileUpload:AllowedExtensions")?.Split(',') ?? new string[0];
        }

        // GET: Lecturers can view their claims
        public async Task<IActionResult> Index()
        {
            var claims = await _context.Claims.OrderByDescending(c => c.SubmittedDate).ToListAsync();
            return View(claims);
        }

        // GET: Submit claim form
        public IActionResult Create()
        {
            return View();
        }

        // POST: Submit claim with file upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Claim claim, IFormFile supportingDocument)
        {
            if (ModelState.IsValid)
            {
                // Handle file upload
                if (supportingDocument != null && supportingDocument.Length > 0)
                {
                    if (supportingDocument.Length > _maxFileSize)
                    {
                        ModelState.AddModelError("supportingDocument", $"File size must be less than {_maxFileSize / 1024 / 1024}MB");
                        return View(claim);
                    }

                    var fileExtension = Path.GetExtension(supportingDocument.FileName).ToLower();
                    if (!_allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("supportingDocument", $"Allowed file types: {string.Join(", ", _allowedExtensions)}");
                        return View(claim);
                    }

                    // Save file
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await supportingDocument.CopyToAsync(fileStream);
                    }

                    claim.DocumentPath = uniqueFileName;
                    claim.OriginalFileName = supportingDocument.FileName;
                }

                claim.SubmittedDate = DateTime.Now;
                claim.Status = ClaimStatus.Submitted;

                _context.Add(claim);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(claim);
        }
    }
}