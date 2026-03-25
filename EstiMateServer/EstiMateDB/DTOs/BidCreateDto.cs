using System;
using System.ComponentModel.DataAnnotations;

namespace EstiMateDB.DTOs
{
    public class BidCreateDto
    {
        [Required]
        public int ProjectId { get; set; }

        [Required]
        public int ContractorId { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int DeliveryDays { get; set; }

        [Required]
        public DateTime ProposedDeadline { get; set; }

        public string? Message { get; set; }
    }
}