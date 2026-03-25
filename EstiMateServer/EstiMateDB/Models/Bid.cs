using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 
namespace EstiMateDB.Models
{
    public class Bid
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [Required]
        public int ContractorId { get; set; }

        [Required] 
        public decimal Price { get; set; }

        [Required] 
        public int DeliveryDays { get; set; }

        [Required]
        public DateTime ProposedDeadline { get; set; }

        public string? Message { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public bool IsAccepted { get; set; } = false; 


        [ForeignKey("ProjectId")]
        public virtual Project Project { get; set; } = null!;

        [ForeignKey("ContractorId")]
        public virtual User Contractor { get; set; } = null!;
    }
}