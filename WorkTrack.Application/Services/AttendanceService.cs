// WorkTrack.Application/Services/AttendanceService.cs

using WorkTrack.Application.Common;
using WorkTrack.Application.DTOs.Attendances;
using WorkTrack.Application.Exceptions;
using WorkTrack.Application.Interfaces;
using WorkTrack.Application.Interfaces.Repositories;
using WorkTrack.Domain.Entities;

namespace WorkTrack.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _attendanceRepository;

    public AttendanceService(IAttendanceRepository attendanceRepository)
    {
        _attendanceRepository = attendanceRepository;
    }

    public async Task<ApiResponse<List<AttendanceResponseDto>>> GetAllAsync()
    {
        var attendances = await _attendanceRepository.GetAllAsync();

        var data = attendances.Select(MapToResponseDto).ToList();

        return ApiResponse<List<AttendanceResponseDto>>.Ok(
            data,
            "Registros de asistencia obtenidos correctamente"
        );
    }

    public async Task<ApiResponse<AttendanceResponseDto>> GetByIdAsync(int attendanceId)
    {
        var attendance = await _attendanceRepository.GetByIdAsync(attendanceId);

        if (attendance == null)
        {
            throw new BusinessException("El registro de asistencia no existe.");
        }

        return ApiResponse<AttendanceResponseDto>.Ok(
            MapToResponseDto(attendance),
            "Registro de asistencia obtenido correctamente"
        );
    }

    public async Task<ApiResponse<List<AttendanceResponseDto>>> GetByDateAsync(DateOnly attendanceDate)
    {
        var attendances = await _attendanceRepository.GetByDateAsync(attendanceDate);

        var data = attendances.Select(MapToResponseDto).ToList();

        return ApiResponse<List<AttendanceResponseDto>>.Ok(
            data,
            "Registros de asistencia obtenidos por fecha correctamente"
        );
    }

    public async Task<ApiResponse<List<AttendanceResponseDto>>> GetByEmployeeIdAsync(int employeeId)
    {
        var employeeExists = await _attendanceRepository.EmployeeExistsAsync(employeeId);

        if (!employeeExists)
        {
            throw new BusinessException("El empleado no existe o se encuentra inactivo.");
        }

        var attendances = await _attendanceRepository.GetByEmployeeIdAsync(employeeId);

        var data = attendances.Select(MapToResponseDto).ToList();

        return ApiResponse<List<AttendanceResponseDto>>.Ok(
            data,
            "Registros de asistencia obtenidos por empleado correctamente"
        );
    }

    public async Task<ApiResponse<AttendanceResponseDto>> GetByEmployeeAndDateAsync(
        int employeeId,
        DateOnly attendanceDate)
    {
        var employeeExists = await _attendanceRepository.EmployeeExistsAsync(employeeId);

        if (!employeeExists)
        {
            throw new BusinessException("El empleado no existe o se encuentra inactivo.");
        }

        var attendance = await _attendanceRepository.GetByEmployeeAndDateAsync(
            employeeId,
            attendanceDate
        );

        if (attendance == null)
        {
            throw new BusinessException("No existe registro de asistencia para este empleado en la fecha indicada.");
        }

        return ApiResponse<AttendanceResponseDto>.Ok(
            MapToResponseDto(attendance),
            "Registro de asistencia obtenido por empleado y fecha correctamente"
        );
    }

    public async Task<ApiResponse<AttendanceResponseDto>> RegisterCheckInAsync(CreateAttendanceDto dto)
    {
        var employeeExists = await _attendanceRepository.EmployeeExistsAsync(dto.EmployeeId);

        if (!employeeExists)
        {
            throw new BusinessException("El empleado no existe o se encuentra inactivo.");
        }

        var existingAttendance = await _attendanceRepository.GetByEmployeeAndDateAsync(
            dto.EmployeeId,
            dto.AttendanceDate
        );

        if (existingAttendance != null)
        {
            throw new BusinessException("El empleado ya tiene un registro de asistencia para esta fecha.");
        }

        var attendance = new Attendance
        {
            EmployeeId = dto.EmployeeId,
            AttendanceDate = dto.AttendanceDate,
            CheckInTime = dto.CheckInTime,
            CheckOutTime = null,
            IsLate = dto.CheckInTime > new TimeOnly(8, 0),
            IsComplete = false,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _attendanceRepository.AddAsync(attendance);

        var createdAttendance = await _attendanceRepository.GetByIdAsync(attendance.AttendanceId);

        return ApiResponse<AttendanceResponseDto>.Ok(
            MapToResponseDto(createdAttendance!),
            "Entrada registrada correctamente"
        );
    }

    public async Task<ApiResponse<AttendanceResponseDto>> RegisterCheckOutAsync(
        int attendanceId,
        UpdateAttendanceDto dto)
    {
        var attendance = await _attendanceRepository.GetByIdAsync(attendanceId);

        if (attendance == null)
        {
            throw new BusinessException("El registro de asistencia no existe.");
        }

        if (attendance.CheckOutTime != null)
        {
            throw new BusinessException("La salida ya fue registrada para este registro de asistencia.");
        }

        if (dto.CheckOutTime == null)
        {
            throw new BusinessException("La hora de salida es obligatoria.");
        }

        if (dto.CheckOutTime <= attendance.CheckInTime)
        {
            throw new BusinessException("La hora de salida debe ser mayor que la hora de entrada.");
        }

        attendance.CheckOutTime = dto.CheckOutTime;
        attendance.IsComplete = true;
        attendance.Notes = dto.Notes ?? attendance.Notes;

        await _attendanceRepository.UpdateAsync(attendance);

        var updatedAttendance = await _attendanceRepository.GetByIdAsync(attendance.AttendanceId);

        return ApiResponse<AttendanceResponseDto>.Ok(
            MapToResponseDto(updatedAttendance!),
            "Salida registrada correctamente"
        );
    }

    private static AttendanceResponseDto MapToResponseDto(Attendance attendance)
    {
        return new AttendanceResponseDto
        {
            AttendanceId = attendance.AttendanceId,
            EmployeeId = attendance.EmployeeId,
            EmployeeName = $"{attendance.Employee.FirstName} {attendance.Employee.LastName}",
            AttendanceDate = attendance.AttendanceDate,
            CheckInTime = attendance.CheckInTime,
            CheckOutTime = attendance.CheckOutTime,
            IsLate = attendance.IsLate,
            IsComplete = attendance.IsComplete,
            Notes = attendance.Notes,
            CreatedAt = attendance.CreatedAt
        };
    }
}