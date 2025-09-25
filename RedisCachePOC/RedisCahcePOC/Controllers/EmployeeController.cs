using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RedisCachePOC.BAL.DTO;
using RedisCachePOC.BAL.Service;
using RedisCachePOC.DAL.Models;

namespace RedisCahcePOC.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService employeeService)
        {
            _service = employeeService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            { 
                var employee = await _service.GetByIdAsync(id);
                if (employee == null) return NotFound();
                return Ok(employee);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add(EmployeeCreateDTO employee)
        {
            try
            { 
                var created = await _service.AddAsync(employee);
                return CreatedAtAction(nameof(GetById), new { id = created }, created);
            }
            catch (Exception ex)
            { 
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update(EmployeeUpdateDTO employee)
        {
            try
            {
                if (employee.Id != employee.Id) return BadRequest();

                var updated = await _service.UpdateAsync(employee);
                if (updated == null) return NotFound();
                return Ok(updated);
            }
            catch (Exception ex)
            { 
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            { 
                var deleted = await _service.DeleteAsync(id);
                if (!deleted) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            { 
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            { 
                var employees = await _service.GetAllAsync();
                return Ok(employees);
            }
            catch (Exception ex)
            { 
                return BadRequest(ex.Message);
            }
        }
    }
}
