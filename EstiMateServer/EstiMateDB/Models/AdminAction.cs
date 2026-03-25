using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstiMateDB.Models
{
    public class AdminAction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AdminUserId { get; set; }

        public int? TargetUserId { get; set; } 

        [Required]
        [MaxLength(100)]
        public string ActionType { get; set; } = null!; // 'BlockUser', 'CancelContract'

        [Required]
        public string Reason { get; set; } = null!;

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [ForeignKey("AdminUserId")]
        public virtual User AdminUser { get; set; } = null!;

        [ForeignKey("TargetUserId")]
        public virtual User? TargetUser { get; set; }
    }
}