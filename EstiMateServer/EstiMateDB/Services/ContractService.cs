using EstiMateDB.Data;
using EstiMateDB.Models;
using Microsoft.EntityFrameworkCore;
using EstiMateDB.Mappers;
using EstiMateDB.DTOs;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace EstiMateDB.Services
{
    public class ContractService
    {
        private readonly EstiMateDbContext _context;
        private readonly ContractMapper _mapper;

        public ContractService(EstiMateDbContext context, ContractMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // READ: get contract by associated Bid ID
        public async Task<ContractReadDto> GetContractByBidIdAsync(int bidId)
        {
            // Шукаємо контракт, який пов'язаний із даним bidId.
            // Припускаємо, що модель Contract має властивість BidId.
            var contractModel = await _context.Contracts
                .Include(c => c.Stages)
                .Include(c => c.Project)
                .Include(c => c.Contractor)
                    .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(c => c.BidId == bidId);

            if (contractModel == null) return null;

            return _mapper.MapToContractReadDto(contractModel);
        }

        // READ: get all contracts
        public async Task<List<ContractReadDto>> GetAllContractsAsync()
        {
            var contractModels = await _context.Contracts
                .Include(c => c.Stages)
                .Include(c => c.Project)
                .Include(c => c.Contractor)
                    .ThenInclude(u => u.Role)
                .OrderByDescending(c => c.StartedAt) // Нові контракти будуть зверху
                .ToListAsync();

            return _mapper.MapToContractReadDtoList(contractModels);
        }

        // READ: get contract by ID with all its stages
        public async Task<ContractReadDto> GetContractByIdWithStagesAsync(int contractId)
        {
            var contractModel = await _context.Contracts
                .Include(c => c.Stages)
                .Include(c => c.Project)
                 .Include(c => c.Contractor)
                    .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(c => c.Id == contractId);

            if (contractModel == null) return null;

            return _mapper.MapToContractReadDto(contractModel);
        }

        // UPDATE: update stage status
        public async Task<bool> UpdateStageStatusAsync(int stageId, string newStatus)
        {
            var stageToUpdate = await _context.ProjectStages.FindAsync(stageId);
            if (stageToUpdate == null) return false;

            // Логіка оновлення
            stageToUpdate.Status = newStatus;

            if (newStatus == "Completed")
            {
                stageToUpdate.CompletionDate = System.DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        // UPDATE: complete project and its associated contract
        public async Task<bool> CompleteProjectAndContractAsync(int projectId)
        {
            var project = await _context.Projects.FindAsync(projectId);
            if (project == null || project.Status != "In Progress") return false;

            var contract = await _context.Contracts
                .FirstOrDefaultAsync(c => c.ProjectId == projectId && c.Status == "Active");

            project.Status = "Completed";
            if (contract != null)
            {
                contract.Status = "Completed";
            }

            await _context.SaveChangesAsync();
            return true;
        }

        // CREATE: create contract and award bid
        public async Task<ContractReadDto> CreateContractAndAwardBidAsync(ContractCreateDto contractDto)
        {
            // first, validate the accepted bid and project status
            var acceptedBid = await _context.Bids
        .Include(b => b.Project)
                    .ThenInclude(p => p.Stages) 
                .Include(b => b.Contractor)
        .FirstOrDefaultAsync(b => b.Id == contractDto.AcceptedBidId);

            if (acceptedBid == null || acceptedBid.Project == null)
            {
                return null;
            }

            // check if project is still open for accepting bids
            if (acceptedBid.Project.Status != "Open")
            {
                return null;
            }

            // create the contract
            var contractModel = new Contract
            {
                ProjectId = acceptedBid.ProjectId,
                ContractorId = acceptedBid.ContractorId,
                BidId = acceptedBid.Id,
                FinalPrice = contractDto.FinalPrice,
                FinalDeadline = contractDto.FinalDeadline,
                StartedAt = System.DateTime.UtcNow,
                Status = "Active",
                Stages = acceptedBid.Project.Stages.Select(s => new ProjectStage
                {
                    Title = s.Title,
                    Status = "Pending",
                    Price = s.Price, 
                    CompletionDate = null,
                    Description = null                  
                }).ToList()
            };

            acceptedBid.IsAccepted = true; 
            acceptedBid.Project.Status = "In Progress"; 

            _context.Contracts.Add(contractModel);
            await _context.SaveChangesAsync();

            return await GetContractByIdWithStagesAsync(contractModel.Id);
        }
    }
}