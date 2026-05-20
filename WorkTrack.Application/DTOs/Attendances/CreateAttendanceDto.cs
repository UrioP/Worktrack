// WorkTrack.Application/DTOs/Attendances/CreateAttendanceDto.cs

namespace WorkTrack.Application.DTOs.Attendances;

public class CreateAttendanceDto
{
    public int EmployeeId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public TimeOnly CheckInTime { get; set; }

    public string? Notes { get; set; }
}