using System.Collections.Generic;

namespace EstiMateDB.DTOs
{
    public class UserReadDto
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public decimal Rating { get; set; }
        public string RoleName { get; set; } // E.g., "Buyer", "Contractor"

    }
}