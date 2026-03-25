using System;

namespace EstiMateDB.DTOs
{
    public class BidReadDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public decimal Price { get; set; }
        public int DeliveryDays { get; set; }
        public DateTime SubmittedAt { get; set; }
        public bool IsAccepted { get; set; }

        // contractor info - details about the user who made the bid
        public UserReadDto Contractor { get; set; }
    }
}