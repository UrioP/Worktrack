namespace WorkTrack.Domain.Entities;

public class Employee
{
    public int EmployeeId { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? DPI { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public DateOnly HireDate { get; set; }

    public int DepartmentId { get; set; }

    public int PositionId { get; set; }

    public int ScheduleId { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Department? Department { get; set; }

    public Position? Position { get; set; }

    public Schedule? Schedule { get; set; }
}