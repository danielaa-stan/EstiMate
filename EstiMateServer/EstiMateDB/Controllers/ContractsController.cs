using EstiMateDB.DTOs;
using EstiMateDB.Models;
using EstiMateDB.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EstiMateDB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractsController : ControllerBase
    {
        private readonly ContractService _contractService;

        public ContractsController(ContractService contractService)
        {
            _contractService = contractService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] ContractCreateDto contractDto)
        {
            // 1. Валідація моделі (перевірка [Required] полів у ContractCreateDto)
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Повертає 400 Bad Request
            }

            try
            {
                // 2. Виклик сервісу, який виконує атомну операцію:
                // - Створює контракт.
                // - Позначає ставку як Accepted.
                // - Оновлює Project.Status на "In Progress".
                var createdContractDto = await _contractService.CreateContractAndAwardBidAsync(contractDto);

                if (createdContractDto == null)
                {
                    // Якщо сервіс повертає null (наприклад, ставка не знайдена, або проєкт вже має контракт)
                    return NotFound("Could not create contract. Project or bid status is invalid."); // Повертає 404 Not Found
                }

                // 3. Успішне створення: повертаємо 201 Created
                // Використовуємо CreatedAtAction, щоб вказати, де можна отримати новий ресурс (GET api/Contracts/{id})
                return CreatedAtAction(
                    nameof(GetContractDetails),
                    new { id = createdContractDto.Id },
                    createdContractDto
                );
            }
            catch (System.Exception ex)
            {
                // Логування та повернення 500 Internal Server Error
                // У реальному проекті тут повинно бути повноцінне логування
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET api/Contracts/bid/1
        [HttpGet("bid/{bidId}")]
        public async Task<IActionResult> GetContractByBidId(int bidId)
        {
            // Припускаємо, що цей метод існує у вашій службі
            var contract = await _contractService.GetContractByBidIdAsync(bidId);

            if (contract == null) return NotFound();

            return Ok(contract);
        }

        // GET api/Contracts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContractReadDto>>> GetAllContracts()
        {
            var contracts = await _contractService.GetAllContractsAsync();
            return Ok(contracts);
        }

        // GET api/Contracts/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetContractDetails(int id)
        {
            var contract = await _contractService.GetContractByIdWithStagesAsync(id);
            if (contract == null) return NotFound();

            return Ok(contract);
        }

        // PUT api/Contracts/project/1/complete

        [HttpPut("project/{projectId}/complete")]
        public async Task<IActionResult> CompleteProject(int projectId)
        {
            var result = await _contractService.CompleteProjectAndContractAsync(projectId);
            if (!result) return BadRequest("Could not complete project.");
            return Ok();
        }

        // PUT api/Contracts/stage/1/status
        [HttpPut("stage/{stageId}/status")]
        public async Task<IActionResult> UpdateStageStatus(int stageId, [FromBody] string newStatus)
        {
            bool updated = await _contractService.UpdateStageStatusAsync(stageId, newStatus);
            if (updated) return NoContent();

            return NotFound();
        }
    }
}