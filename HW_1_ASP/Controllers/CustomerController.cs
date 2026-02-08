using Microsoft.AspNetCore.Mvc;
using HW_1_ASP.Models;
using HW_1_ASP.Interfaces;

namespace HW_1_ASP.Controllers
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
        public async Task<ActionResult<IEnumerable<Customer>>> GetAll()
        {
            var customers = await _customerService.GetAllSortedByNameAsync();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetById(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);
            if (customer == null) return NotFound();
            return Ok(customer);
        }

        [HttpGet("born-after-2000")]
        public async Task<ActionResult<IEnumerable<Customer>>> GetBornAfter2000()
        {
            return Ok(await _customerService.GetBornAfter2000Async());
        }

        [HttpPost]
        public async Task<ActionResult> Create(Customer customer)
        {
            await _customerService.AddAsync(customer);
            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _customerService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Customer customer)
        {
            if (id != customer.Id) return BadRequest();
            await _customerService.UpdateAsync(customer);
            return Ok();
        }

        [HttpPatch("{id}/birthyear")]
        public async Task<IActionResult> UpdateBirthYear(int id, [FromBody] int year)
        {
            await _customerService.UpdateBirthYearAsync(id, year);
            return Ok();
        }

        [HttpPost("delete-many")]
        public async Task<IActionResult> DeleteMany([FromBody] List<int> ids)
        {
            await _customerService.DeleteManyAsync(ids);
            return NoContent();
        }

        [HttpGet("unique-names")]
        public async Task<ActionResult<IEnumerable<string>>> GetUniqueNames()
        {
            return Ok(await _customerService.GetUniqueNamesAsync());
        }
    }
}