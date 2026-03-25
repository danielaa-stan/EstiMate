using System;
using System.ComponentModel.DataAnnotations;

namespace EstiMateDB.DTOs
{
    public class ContractCreateDto
    {
        [Required]
        public int AcceptedBidId { get; set; }

        // other fields (ProjectId, ContractorId, FinalPrice, FinalDeadline)
        // can be received from AcceptedBidId from the server side logic.
        // we exclude them from the DTO to avoid redundancy and potential inconsistencies.

        [Required]
        public decimal FinalPrice { get; set; }

        [Required]
        public DateTime FinalDeadline { get; set; }

    }
}