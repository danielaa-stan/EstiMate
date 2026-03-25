using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstiMateDB.Models
{
    public class ProjectStage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ContractId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "money")]
        public decimal Price { get; set; } 

        public DateTime EstimatedDate { get; set; }
        public DateTime? CompletionDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // 'Pending', 'Review', 'Paid', 'Completed'

        // Навігаційна Властивість
        [ForeignKey("ContractId")]
        public virtual Contract Contract { get; set; } = null!;
    }
}