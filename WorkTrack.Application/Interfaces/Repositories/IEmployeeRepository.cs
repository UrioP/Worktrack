// WorkTrack.Application/Interfaces/Repositories/IEmployeeRepository.cs

using WorkTrack.Domain.Entities;

namespace WorkTrack.Application.Interfaces.Repositories;

public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetAllActiveAsync();

    Task<Employee?> GetActiveByIdAsync(int id);

    Task<Employee?> GetByIdAsync(int id);

    Task AddAsync(Employee employee);

    Task SaveChangesAsync();
}