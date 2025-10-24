namespace contract_claim_part2
{
    public class ClaimStatus
    {
        public static object Submitted { get; internal set; }
        public static object UnderReview { get; internal set; }
        public static object Rejected { get; internal set; }
    }
}
