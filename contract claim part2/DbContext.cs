namespace contract_claim_part2.ContractClaimSystem.Data
{
    public class DbContext
    {
        private DbContextOptions<ApplicationDbContext> options;
        private DbContextOptions<global::ContractClaimSystem.Data.ApplicationDbContext> options1;

        public DbContext(DbContextOptions<ApplicationDbContext> options)
        {
            this.options = options;
        }

        public DbContext(DbContextOptions<global::ContractClaimSystem.Data.ApplicationDbContext> options1)
        {
            this.options1 = options1;
        }
    }
}