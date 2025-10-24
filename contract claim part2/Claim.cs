using System.ComponentModel.DataAnnotations;

namespace contract_claim_part2
{
    

namespace ContractClaimSystem.Models
    {
        public class Claim
        {
            public int Id { get; set; }

            [Required]
            public string LecturerName { get; set; }

            [Required]
            [Display(Name = "Claim Date")]
            public DateTime ClaimDate { get; set; } = DateTime.Now;

            [Required]
            [Display(Name = "Hours Worked")]
            [Range(1, 200, ErrorMessage = "Hours must be between 1 and 200")]
            public decimal HoursWorked { get; set; }

            [Required]
            [Display(Name = "Hourly Rate (R)")]
            [Range(100, 1000, ErrorMessage = "Hourly rate must be between R100 and R1000")]
            public decimal HourlyRate { get; set; }

            [Display(Name = "Total Amount")]
            public decimal TotalAmount => HoursWorked * HourlyRate;

            [Display(Name = "Additional Notes")]
            public string? Notes { get; set; }

            [Display(Name = "Document Path")]
            public string? DocumentPath { get; set; }

            [Display(Name = "Original File Name")]
            public string? OriginalFileName { get; set; }

            public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;
            public DateTime SubmittedDate { get; set; } = DateTime.Now;
            public DateTime? ApprovedDate { get; set; }
            public string? ApprovedBy { get; set; }
        }

        public enum ClaimStatus
        {
            Submitted,
            UnderReview,
            Approved,
            Rejected,
            Paid
        }
    }
}

