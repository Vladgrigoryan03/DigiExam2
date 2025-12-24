using DigiExam.Application.DTOs.HistoryDto;
using DigiExam.Application.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace DigiExam.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistoryController : ControllerBase
    {
        private readonly IHistoryService _historyService;

        public HistoryController(IHistoryService historyService)
        {
            _historyService = historyService;
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<ResponceHistoryDto>>> GetAllAsync()
        {
            var history = await _historyService.GetAllAsync();
            return Ok(history);
        }

        [HttpGet("id")]

        public async Task<ActionResult<ResponceHistoryDto>> GetByIdAsync(int id)
        {
            var history = await _historyService.GetByIdAsync(id);
            return Ok(history);
        }

        [HttpGet("GetAllPagination{customerId}")]

        public async Task<ActionResult<IEnumerable<ResponceHistoryDto>>> GetHistoriesByCustomerIdAsync(int customerId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 5)
        {
            var history = await _historyService.GetHistoriesByCustomerIdAsync(customerId, pageNumber, pageSize);
            return Ok(history);
        }
    }
}
