using EstiMateDB.Services;
using EstiMateDB.Models;
using Microsoft.AspNetCore.Mvc;
using EstiMateDB.DTOs;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace EstiMateDB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BidsController : ControllerBase
    {
        private readonly BidService _bidService;

        public BidsController(BidService bidService)
        {
            _bidService = bidService;
        }

        // POST api/Bids
        [HttpPost]
        public async Task<IActionResult> CreateBid([FromBody] BidCreateDto bidDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var createdBidDto = await _bidService.AddBidAsync(bidDto);

            if (createdBidDto == null)
            {
                return BadRequest("Project not found or has not been opened for bids.");
            }

            return CreatedAtAction(nameof(GetBidsByProjectId), new { projectId = createdBidDto.ProjectId }, createdBidDto);
        }

        // GET api/Bids/project/1 (Отримати всі ставки по проєкту)
        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<List<BidReadDto>>> GetBidsByProjectId(int projectId)
        {
            var bids = await _bidService.GetBidsByProjectIdAsync(projectId);
            return Ok(bids);
        }

        // GET api/Bids/{id}
        [HttpGet("{bidId}")]
        public async Task<ActionResult<BidReadDto>> GetBidById(int bidId)
        {
            var bid = await _bidService.GetBidByIdAsync(bidId);

            if (bid == null)
            {
                return NotFound();
            }

            return Ok(bid);
        }
    }
}