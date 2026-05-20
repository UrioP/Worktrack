// WorkTrack.Api/Controllers/AttendancesController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkTrack.Api.Security;
using WorkTrack.Application.Common;
using WorkTrack.Application.DTOs.Attendances;
using WorkTrack.Application.Interfaces;

namespace WorkTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendancesController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public AttendancesController(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    [HttpGet]
    [AuthorizeByPermission(Permissions.AttendanceView)]
    public async Task<IActionResult> GetAttendances()
    {
        var response = await _attendanceService.GetAllAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    [AuthorizeByPermission(Permissions.AttendanceView)]
    public async Task<IActionResult> GetAttendance(int id)
    {
        var response = await _attendanceService.GetByIdAsync(id);
        return Ok(response);
    }

    [HttpGet("date/{date}")]
    [AuthorizeByPermission(Permissions.AttendanceView)]
    public async Task<IActionResult> GetAttendancesByDate(DateOnly date)
    {
        var response = await _attendanceService.GetByDateAsync(date);
        return Ok(response);
    }

    [HttpGet("employee/{employeeId}")]
    [AuthorizeByPermission(Permissions.AttendanceView)]
    public async Task<IActionResult> GetAttendancesByEmployee(int employeeId)
    {
        var response = await _attendanceService.GetByEmployeeIdAsync(employeeId);
        return Ok(response);
    }

    [HttpGet("employee/{employeeId}/date/{date}")]
    [AuthorizeByPermission(Permissions.AttendanceView)]
    public async Task<IActionResult> GetAttendanceByEmployeeAndDate(int employeeId, DateOnly date)
    {
        var response = await _attendanceService.GetByEmployeeAndDateAsync(employeeId, date);
        return Ok(response);
    }

    [HttpPost("check-in")]
    [AuthorizeByPermission(Permissions.AttendanceRegister)]
    public async Task<IActionResult> RegisterCheckIn(CreateAttendanceDto dto)
    {
        var response = await _attendanceService.RegisterCheckInAsync(dto);
        return Ok(response);
    }

    [HttpPut("{id}/check-out")]
    [AuthorizeByPermission(Permissions.AttendanceRegister)]
    public async Task<IActionResult> RegisterCheckOut(int id, UpdateAttendanceDto dto)
    {
        var response = await _attendanceService.RegisterCheckOutAsync(id, dto);
        return Ok(response);
    }
}