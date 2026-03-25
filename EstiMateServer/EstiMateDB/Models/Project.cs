using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Потрібно для [ForeignKey]

namespace EstiMateDB.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        public int BuyerId { get; set; }

        public DateTime EstimatedDeadline { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Open";

        [Required]
        public decimal InitialBudget { get; set; }

        public DateTime PostDate { get; set; } = DateTime.UtcNow;

        [ForeignKey("BuyerId")]
        public virtual User Buyer { get; set; } = null!;

        public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();
        public virtual ICollection<ProjectStage> Stages { get; set; } = new List<ProjectStage>();
    }
}