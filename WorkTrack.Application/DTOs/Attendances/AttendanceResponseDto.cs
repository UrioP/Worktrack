// WorkTrack.Application/DTOs/Attendances/AttendanceResponseDto.cs

namespace WorkTrack.Application.DTOs.Attendances;

public class AttendanceResponseDto
{
    public int AttendanceId { get; set; }

    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public DateOnly AttendanceDate { get; set; }

    public TimeOnly CheckInTime { get; set; }

    public TimeOnly? CheckOutTime { get; set; }

    public bool IsLate { get; set; }

    public bool IsComplete { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
}