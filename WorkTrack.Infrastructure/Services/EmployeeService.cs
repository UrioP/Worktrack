// WorkTrack.Infrastructure/Services/EmployeeService.cs

using Microsoft.EntityFrameworkCore;
using WorkTrack.Application.DTOs.Employees;
using WorkTrack.Application.Interfaces;
using WorkTrack.Domain.Entities;
using WorkTrack.Infrastructure.Persistence;

namespace WorkTrack.Infrastructure.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EmployeeResponseDto>> GetAllAsync()
    {
        return await _context.Employees
            .Where(e => e.IsActive)
            .Select(e => new EmployeeResponseDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode,
                FirstName = e.FirstName,
                LastName = e.LastName,
                DPI = e.DPI,
                Phone = e.Phone,
                Address = e.Address,
                HireDate = e.HireDate,
                DepartmentId = e.DepartmentId,
                PositionId = e.PositionId,
                ScheduleId = e.ScheduleId,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Employees
            .Where(e => e.EmployeeId == id && e.IsActive)
            .Select(e => new EmployeeResponseDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode,
                FirstName = e.FirstName,
                LastName = e.LastName,
                DPI = e.DPI,
                Phone = e.Phone,
                Address = e.Address,
                HireDate = e.HireDate,
                DepartmentId = e.DepartmentId,
                PositionId = e.PositionId,
                ScheduleId = e.ScheduleId,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<int> CreateAsync(CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            EmployeeCode = dto.EmployeeCode,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DPI = dto.DPI,
            Phone = dto.Phone,
            Address = dto.Address,
            HireDate = dto.HireDate,
            DepartmentId = dto.DepartmentId,
            PositionId = dto.PositionId,
            ScheduleId = dto.ScheduleId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return employee.EmployeeId;
    }

    public async Task<bool> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee == null || !employee.IsActive)
        {
            return false;
        }

        employee.EmployeeCode = dto.EmployeeCode;
        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.DPI = dto.DPI;
        employee.Phone = dto.Phone;
        employee.Address = dto.Address;
        employee.HireDate = dto.HireDate;
        employee.DepartmentId = dto.DepartmentId;
        employee.PositionId = dto.PositionId;
        employee.ScheduleId = dto.ScheduleId;
        employee.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee == null || !employee.IsActive)
        {
            return false;
        }

        employee.IsActive = false;
        await _context.SaveChangesAsync();

        return true;
    }
}