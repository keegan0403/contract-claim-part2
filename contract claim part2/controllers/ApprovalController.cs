using Microsoft.AspNetCore.Mvc;

namespace contract_claim_part2.controllers
{
    using contract_claim_part2.ContractClaimSystem.Data;
 
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    namespace ContractClaimSystem.Controllers
    {
        public class ApprovalController : Controller
        {
            private readonly ApplicationDbContext _context;

            public ApprovalController(ApplicationDbContext context)
            {
                _context = context;
            }

            // GET: Approval dashboard for coordinators/managers
            public async Task<IActionResult> Index()
            {
                var pendingClaims = await _context.Claims
                    .Where(c => c.Status == ClaimStatus.Submitted || c.Status == ClaimStatus.UnderReview)
                    .OrderBy(c => c.SubmittedDate)
                    .ToListAsync();

                return View(pendingClaims);
            }

            // POST: Approve a claim
            [HttpPost]
            public async Task<IActionResult> Approve(int id)
            {
                var claim = await _context.Claims.FindAsync(id);
                if (claim == null)
                {
                    return NotFound();
                }

                claim.Status = ClaimStatus.Approved;
                claim.ApprovedDate = DateTime.Now;
                claim.ApprovedBy = "Coordinator"; // In real app, get from logged in user

                _context.Update(claim);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // POST: Reject a claim
            [HttpPost]
            public async Task<IActionResult> Reject(int id)
            {
                var claim = await _context.Claims.FindAsync(id);
                if (claim == null)
                {
                    return NotFound();
                }

                claim.Status = ClaimStatus.Rejected;
                claim.ApprovedDate = DateTime.Now;
                claim.ApprovedBy = "Coordinator";

                _context.Update(claim);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
        }
    }
    }