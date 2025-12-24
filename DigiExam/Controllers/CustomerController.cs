using DigiExam.Application.DTOs.CustomerDto;
using DigiExam.Application.DTOs.HistoryDto;
using DigiExam.Application.ServiceInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace DigiExam.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
       private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<ResponceCustomerDto>>> GetAllAsync()
        {
            var customer = await _customerService.GetAllAsync();
            return Ok(customer);
        }

        [HttpGet("id")]

        public async Task<ActionResult<ResponceHistoryDto>> GetByIdAsync(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);
            return Ok(customer);
        }

        [HttpPost]

        public async Task<ActionResult<int>> CreateAsync([FromQuery] CreateCustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var customer = await _customerService.CreateAsync(dto);
            return Ok(customer);
        }

        [HttpPut]

        public async Task<ActionResult> UpdateAsync([FromQuery] UpdateCustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var customer = await _customerService.UpdateAsync(dto);
            return Ok(customer);
        }

        [HttpDelete("id")]

        public async Task<ActionResult> DeleteAsync(int id)
        {
            var deletedCustomer = await _customerService.DeleteAsync(id);
            return Ok(deletedCustomer);
        }

        [HttpGet("GetBalanceById{customerId}")]

        public async Task<ActionResult<int>> GetCustomerBalance(int customerId)
        {
            var balance = await _customerService.GetCustomerBalance(customerId);
            return Ok(balance);
        }

        [HttpPost("AddAmount")]

        public async Task<ActionResult> AddAmountForCustomer(int customerId, int amount)
        {
            var add = await _customerService.AddAmountForCustomer(customerId, amount);
            return Ok(add);
        }


        [HttpPost("SubAmount")]

        public async Task<ActionResult> SubAmountForCustomer(int customerId, int amount)
        {
            var add = await _customerService.AddAmountForCustomer(customerId, amount);
            return Ok(add);
        }





    }
}
