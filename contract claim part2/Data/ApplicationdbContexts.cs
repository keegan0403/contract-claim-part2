using System.Security.Claims;
using contract_claim_part2.ContractClaimSystem.Data;

namespace contract_claim_part2.Data
{
    using Microsoft.EntityFrameworkCore;
    using ContractClaimSystem.Models;
}
    namespace ContractClaimSystem.Data
    {
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

            public DbSet<Claim> Claims { get; set; }
        }
    }