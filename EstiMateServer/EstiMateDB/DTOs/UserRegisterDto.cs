using System.ComponentModel.DataAnnotations;

namespace EstiMateDB.DTOs
{
    public class UserRegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Password { get; set; } // Plain text password; will be hashed before storing

        [Required]
        public int RoleId { get; set; } // Role assigned to the user (2 - buyer, 3 - contractor)
    }
}