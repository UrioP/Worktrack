// WorkTrack.Infrastructure/Services/EmployeeService.cs

using WorkTrack.Application.Common;
using WorkTrack.Application.DTOs.Employees;
using WorkTrack.Application.Interfaces;
using WorkTrack.Application.Interfaces.Repositories;
using WorkTrack.Domain.Entities;

namespace WorkTrack.Infrastructure.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<ApiResponse<IEnumerable<EmployeeResponseDto>>> GetAllAsync()
    {
        var employees = await _employeeRepository.GetAllActiveAsync();

        var result = employees.Select(e => new EmployeeResponseDto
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
        });

        return ApiResponse<IEnumerable<EmployeeResponseDto>>.Ok(result, "Empleados obtenidos correctamente");
    }

    public async Task<ApiResponse<EmployeeResponseDto>> GetByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetActiveByIdAsync(id);

        if (employee == null)
        {
            return ApiResponse<EmployeeResponseDto>.Fail("Empleado no encontrado");
        }

        var result = new EmployeeResponseDto
        {
            EmployeeId = employee.EmployeeId,
            EmployeeCode = employee.EmployeeCode,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            DPI = employee.DPI,
            Phone = employee.Phone,
            Address = employee.Address,
            HireDate = employee.HireDate,
            DepartmentId = employee.DepartmentId,
            PositionId = employee.PositionId,
            ScheduleId = employee.ScheduleId,
            IsActive = employee.IsActive,
            CreatedAt = employee.CreatedAt
        };

        return ApiResponse<EmployeeResponseDto>.Ok(result, "Empleado obtenido correctamente");
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateEmployeeDto dto)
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

        await _employeeRepository.AddAsync(employee);
        await _employeeRepository.SaveChangesAsync();

        return ApiResponse<int>.Ok(employee.EmployeeId, "Empleado creado correctamente");
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);

        if (employee == null || !employee.IsActive)
        {
            return ApiResponse<bool>.Fail("Empleado no encontrado");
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

        await _employeeRepository.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Empleado actualizado correctamente");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);

        if (employee == null || !employee.IsActive)
        {
            return ApiResponse<bool>.Fail("Empleado no encontrado");
        }

        employee.IsActive = false;

        await _employeeRepository.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Empleado eliminado correctamente");
    }
}