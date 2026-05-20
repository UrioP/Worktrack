// WorkTrack.Application/Interfaces/Repositories/IAttendanceRepository.cs

using WorkTrack.Domain.Entities;

namespace WorkTrack.Application.Interfaces.Repositories;

public interface IAttendanceRepository
{
    Task<List<Attendance>> GetAllAsync();

    Task<Attendance?> GetByIdAsync(int attendanceId);

    Task<Attendance?> GetByEmployeeAndDateAsync(int employeeId, DateOnly attendanceDate);

    Task<List<Attendance>> GetByDateAsync(DateOnly attendanceDate);

    Task<List<Attendance>> GetByEmployeeIdAsync(int employeeId);

    Task AddAsync(Attendance attendance);

    Task UpdateAsync(Attendance attendance);

    Task<bool> EmployeeExistsAsync(int employeeId);
}