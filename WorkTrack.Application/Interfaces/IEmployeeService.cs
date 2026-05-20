// WorkTrack.Application/Interfaces/IEmployeeService.cs

using WorkTrack.Application.Common;
using WorkTrack.Application.DTOs.Employees;

namespace WorkTrack.Application.Interfaces;

public interface IEmployeeService
{
    Task<ApiResponse<IEnumerable<EmployeeResponseDto>>> GetAllAsync();

    Task<ApiResponse<EmployeeResponseDto>> GetByIdAsync(int id);

    Task<ApiResponse<int>> CreateAsync(CreateEmployeeDto dto);

    Task<ApiResponse<bool>> UpdateAsync(int id, UpdateEmployeeDto dto);

    Task<ApiResponse<bool>> DeleteAsync(int id);
}