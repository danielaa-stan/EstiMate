using System;
using System.ComponentModel.DataAnnotations;

namespace EstiMateDB.DTOs
{
    public class ProjectCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public int BuyerId { get; set; } // FK to User

        [Required]
        public DateTime EstimatedDeadline { get; set; }

        [Required]
        public decimal InitialBudget { get; set; }
    }
}