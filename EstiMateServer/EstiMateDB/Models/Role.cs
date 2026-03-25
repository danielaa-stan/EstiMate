using EstiMateDB.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EstiMateDB.Models
{
    public class Role
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } // 'Buyer', 'Contractor', 'Admin'
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}
