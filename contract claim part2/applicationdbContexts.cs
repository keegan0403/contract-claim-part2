using System.Collections.Generic;
using contract_claim_part2.ContractClaimSystem.Models;

namespace contract_claim_part2
{
namespace ContractClaimSystem.Data
    {
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

            public DbSet<Claim> Claims { get; set; }

            internal async Task SaveChangesAsync()
            {
                throw new NotImplementedException();
            }

            internal void Update(object claim)
            {
                throw new NotImplementedException();
            }
        }
    }
}
