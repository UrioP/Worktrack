// WorkTrack.Api/Controllers/EmployeesController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkTrack.Api.Security;
using WorkTrack.Application.Common;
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
    [AuthorizeByPermission(Permissions.EmployeesView)]
    public async Task<IActionResult> GetEmployees()
    {
        var response = await _employeeService.GetAllAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    [AuthorizeByPermission(Permissions.EmployeesView)]
    public async Task<IActionResult> GetEmployee(int id)
    {
        var response = await _employeeService.GetByIdAsync(id);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    [HttpPost]
    [AuthorizeByPermission(Permissions.EmployeesCreate)]
    public async Task<IActionResult> CreateEmployee(CreateEmployeeDto dto)
    {
        var response = await _employeeService.CreateAsync(dto);
        return Ok(response);
    }

    [HttpPut("{id}")]
    [AuthorizeByPermission(Permissions.EmployeesUpdate)]
    public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
    {
        var response = await _employeeService.UpdateAsync(id, dto);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }

    [HttpDelete("{id}")]
    [AuthorizeByPermission(Permissions.EmployeesDelete)]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var response = await _employeeService.DeleteAsync(id);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }
}