// WorkTrack.Infrastructure/Repositories/AttendanceRepository.cs

using Microsoft.EntityFrameworkCore;
using WorkTrack.Application.Interfaces.Repositories;
using WorkTrack.Domain.Entities;
using WorkTrack.Infrastructure.Persistence;

namespace WorkTrack.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly AppDbContext _context;

    public AttendanceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Attendance>> GetAllAsync()
    {
        return await _context.Attendances
            .Include(a => a.Employee)
            .Where(a => a.Employee.IsActive)
            .OrderByDescending(a => a.AttendanceDate)
            .ThenByDescending(a => a.CheckInTime)
            .ToListAsync();
    }

    public async Task<Attendance?> GetByIdAsync(int attendanceId)
    {
        return await _context.Attendances
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(a => a.AttendanceId == attendanceId);
    }

    public async Task<Attendance?> GetByEmployeeAndDateAsync(int employeeId, DateOnly attendanceDate)
    {
        return await _context.Attendances
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(a =>
                a.EmployeeId == employeeId &&
                a.AttendanceDate == attendanceDate);
    }

    public async Task<List<Attendance>> GetByDateAsync(DateOnly attendanceDate)
    {
        return await _context.Attendances
            .Include(a => a.Employee)
            .Where(a =>
                a.AttendanceDate == attendanceDate &&
                a.Employee.IsActive)
            .OrderBy(a => a.CheckInTime)
            .ToListAsync();
    }

    public async Task<List<Attendance>> GetByEmployeeIdAsync(int employeeId)
    {
        return await _context.Attendances
            .Include(a => a.Employee)
            .Where(a =>
                a.EmployeeId == employeeId &&
                a.Employee.IsActive)
            .OrderByDescending(a => a.AttendanceDate)
            .ThenByDescending(a => a.CheckInTime)
            .ToListAsync();
    }

    public async Task AddAsync(Attendance attendance)
    {
        await _context.Attendances.AddAsync(attendance);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Attendance attendance)
    {
        _context.Attendances.Update(attendance);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> EmployeeExistsAsync(int employeeId)
    {
        return await _context.Employees
            .AnyAsync(e => e.EmployeeId == employeeId && e.IsActive);
    }
}