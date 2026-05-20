// WorkTrack.Application/Common/Permissions.cs

namespace WorkTrack.Application.Common;

public static class Permissions
{
    public const string EmployeesView = "Employees.View";
    public const string EmployeesCreate = "Employees.Create";
    public const string EmployeesUpdate = "Employees.Update";
    public const string EmployeesDelete = "Employees.Delete";

    public const string AttendanceView = "Attendance.View";
    public const string AttendanceRegister = "Attendance.Register";

    public const string RolesManage = "Roles.Manage";
    public const string PermissionsManage = "Permissions.Manage";
}