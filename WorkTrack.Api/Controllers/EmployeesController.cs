// WorkTrack.Api/Controllers/EmployeesController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkTrack.Application.DTOs.Employees;
using WorkTrack.Application.Interfaces;

namespace WorkTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetEmployees()
    {
        var employees = await _employeeService.GetAllAsync();

        return Ok(employees);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeResponseDto>> GetEmployee(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);

        if (employee == null)
        {
            return NotFound("Empleado no encontrado");
        }

        return Ok(employee);
    }

    [HttpPost]
    public async Task<ActionResult> CreateEmployee(CreateEmployeeDto dto)
    {
        var employeeId = await _employeeService.CreateAsync(dto);

        return Ok(new
        {
            message = "Empleado creado correctamente",
            employeeId
        });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
    {
        var updated = await _employeeService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound("Empleado no encontrado");
        }

        return Ok(new
        {
            message = "Empleado actualizado correctamente"
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteEmployee(int id)
    {
        var deleted = await _employeeService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound("Empleado no encontrado");
        }

        return Ok(new
        {
            message = "Empleado eliminado correctamente"
        });
    }
}