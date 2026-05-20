// WorkTrack.Infrastructure/Repositories/EmployeeRepository.cs

using Microsoft.EntityFrameworkCore;
using WorkTrack.Application.Interfaces.Repositories;
using WorkTrack.Domain.Entities;
using WorkTrack.Infrastructure.Persistence;

namespace WorkTrack.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Employee>> GetAllActiveAsync()
    {
        return await _context.Employees
            .Where(e => e.IsActive)
            .ToListAsync();
    }

    public async Task<Employee?> GetActiveByIdAsync(int id)
    {
        return await _context.Employees
            .FirstOrDefaultAsync(e => e.EmployeeId == id && e.IsActive);
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees
            .FirstOrDefaultAsync(e => e.EmployeeId == id);
    }

    public async Task AddAsync(Employee employee)
    {
        await _context.Employees.AddAsync(employee);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}