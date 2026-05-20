// WorkTrack.Application/DTOs/Attendances/UpdateAttendanceDto.cs

namespace WorkTrack.Application.DTOs.Attendances;

public class UpdateAttendanceDto
{
    public TimeOnly? CheckOutTime { get; set; }

    public string? Notes { get; set; }
}