using System;
using System.Collections.Generic;

namespace EstiMateDB.DTOs
{
    public class ProjectReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public decimal InitialBudget { get; set; }
        public DateTime EstimatedDeadline { get; set; }
        public DateTime PostDate { get; set; }

        //buyer info - details about the user who posted the project
        public UserReadDto Buyer { get; set; }

        // Колекції (якщо потрібно)
        public ICollection<BidReadDto> Bids { get; set; }
    }
}