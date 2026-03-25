using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 
namespace EstiMateDB.Models
{
    public class Contract
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProjectId { get; set; } 

        [Required]
        public int BidId { get; set; } 

        [Required]
        public int ContractorId { get; set; }


        [Required]
        [Column(TypeName = "money")]
        public decimal FinalPrice { get; set; }

        [Required]
        public DateTime FinalDeadline { get; set; }

        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? FinishedAt { get; set; } 

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Active"; // 'Active', 'Completed', 'Canceled'


        [ForeignKey("ProjectId")]
        public virtual Project Project { get; set; } = null!;

        [ForeignKey("BidId")]
        public virtual Bid AcceptedBid { get; set; } = null!;

        [ForeignKey("ContractorId")]
        public virtual User Contractor { get; set; } = null!;

        public virtual ICollection<ProjectStage> Stages { get; set; } = new List<ProjectStage>();
    }
}