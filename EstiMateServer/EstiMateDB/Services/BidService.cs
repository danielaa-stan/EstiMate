using EstiMateDB.Data;
using EstiMateDB.DTOs;
using EstiMateDB.Mappers;
using EstiMateDB.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EstiMateDB.Services
{
    public class BidService
    {
        private readonly EstiMateDbContext _context;
        private readonly BidMapper _mapper;

        public BidService(EstiMateDbContext context, BidMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Get all bids
        public async Task<List<BidReadDto>> GetAllBidsAsync()
        {
            var bids = await _context.Bids
                .Include(b => b.Contractor)
                    .ThenInclude(u => u.Role)
                .Include(b => b.Project)
                .ToListAsync();

            return _mapper.MapToBidReadDtoList(bids);
        }

        // Get bid by ID
        public async Task<BidReadDto> GetBidByIdAsync(int bidId)
        {
            var bid = await _context.Bids
                .Include(b => b.Contractor)
                    .ThenInclude(u => u.Role)
                .Include(b => b.Project)
                .FirstOrDefaultAsync(b => b.Id == bidId);

            if (bid == null) return null;

            return _mapper.MapToBidReadDto(bid);
        }

        // Get bids by project ID
        public async Task<List<BidReadDto>> GetBidsByProjectIdAsync(int projectId)
        {
            var bids = await _context.Bids
                .Include(b => b.Contractor)
                    .ThenInclude(u => u.Role)
                .Where(b => b.ProjectId == projectId)
                .ToListAsync();

            return _mapper.MapToBidReadDtoList(bids);
        }

        // Add a new bid
        public async Task<BidReadDto> AddBidAsync(BidCreateDto bidDto)
        {
            var bid = _mapper.MapToBid(bidDto);
            bid.SubmittedAt = System.DateTime.UtcNow;
            bid.IsAccepted = false;

            _context.Bids.Add(bid);
            await _context.SaveChangesAsync();

            // IMPORTANT: Reload with related data including Role
            var savedBid = await _context.Bids
                .Include(b => b.Contractor)
                    .ThenInclude(u => u.Role)          // ✅ Make sure Role is loaded
                .Include(b => b.Project)
                .FirstOrDefaultAsync(b => b.Id == bid.Id);

            // Check if savedBid or Contractor is null
            if (savedBid == null)
            {
                throw new System.Exception("Failed to retrieve saved bid");
            }

            return _mapper.MapToBidReadDto(savedBid);
        }

        // Accept a bid
        public async Task<bool> AcceptBidAsync(int bidId)
        {
            var bid = await _context.Bids.FindAsync(bidId);
            if (bid == null) return false;

            bid.IsAccepted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        // Delete a bid
        public async Task<bool> DeleteBidAsync(int bidId)
        {
            var bid = await _context.Bids.FindAsync(bidId);
            if (bid == null) return false;

            _context.Bids.Remove(bid);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}