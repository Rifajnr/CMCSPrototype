using System.ComponentModel.DataAnnotations;

namespace CMCSPrototype.Models
{
    public class Claim
    {
        [Key]
        public int ClaimID { get; set; }

        [Required]
        public required string LecturerName { get; set; }

        [Required]
        public double HoursWorked { get; set; }

        [Required]
        public double HourlyRate { get; set; }

        public double TotalAmount => HoursWorked * HourlyRate;

        public string Status { get; set; } = "Pending";
        public object LecturerID { get; internal set; }
    }
}
