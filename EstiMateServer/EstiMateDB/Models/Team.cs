using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstiMateDB.Models
{
    public class Team
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        public int? LeaderUserId { get; set; }

        [ForeignKey("LeaderUserId")]
        public virtual User? Leader { get; set; }

        public virtual ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();

    }
}