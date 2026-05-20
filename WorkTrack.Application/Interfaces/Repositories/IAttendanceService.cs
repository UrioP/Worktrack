// WorkTrack.Application/Interfaces/IAttendanceService.cs

using WorkTrack.Application.Common;
using WorkTrack.Application.DTOs.Attendances;

namespace WorkTrack.Application.Interfaces;

public interface IAttendanceService
{
    Task<ApiResponse<List<AttendanceResponseDto>>> GetAllAsync();

    Task<ApiResponse<AttendanceResponseDto>> GetByIdAsync(int attendanceId);

    Task<ApiResponse<List<AttendanceResponseDto>>> GetByDateAsync(DateOnly attendanceDate);

    Task<ApiResponse<List<AttendanceResponseDto>>> GetByEmployeeIdAsync(int employeeId);

    Task<ApiResponse<AttendanceResponseDto>> GetByEmployeeAndDateAsync(int employeeId, DateOnly attendanceDate);

    Task<ApiResponse<AttendanceResponseDto>> RegisterCheckInAsync(CreateAttendanceDto dto);

    Task<ApiResponse<AttendanceResponseDto>> RegisterCheckOutAsync(int attendanceId, UpdateAttendanceDto dto);
}