using System;
using System.Collections.Generic;
using EstiMateDB.DTOs;

namespace EstiMateDB.DTOs
{
    public class ContractReadDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }

        // Final terms of the contract
        public decimal FinalPrice { get; set; }
        public DateTime FinalDeadline { get; set; }

        public DateTime StartedAt { get; set; }
        public string Status { get; set; }

        // contractor info - details about the user who holds the contract
        public UserReadDto Contractor { get; set; }

        // project info - details about the project associated with the contract
        // stages list
        //public ICollection<StageReadDto> Stages { get; set; }
    }
}