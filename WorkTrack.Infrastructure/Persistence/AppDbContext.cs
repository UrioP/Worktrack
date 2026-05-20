// WorkTrack.Infrastructure/Persistence/AppDbContext.cs

using Microsoft.EntityFrameworkCore;
using WorkTrack.Domain.Entities;

namespace WorkTrack.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Attendance> Attendances => Set<Attendance>();

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Department>()
            .HasIndex(d => d.Name)
            .IsUnique();

        modelBuilder.Entity<Position>()
            .HasIndex(p => p.Name)
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.EmployeeCode)
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.DPI)
            .IsUnique();

        modelBuilder.Entity<Attendance>()
            .HasKey(a => a.AttendanceId);

        modelBuilder.Entity<Attendance>()
            .HasIndex(a => new { a.EmployeeId, a.AttendanceDate })
            .IsUnique();

        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Employee)
            .WithMany()
            .HasForeignKey(a => a.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Role>()
            .HasKey(r => r.RoleId);

        modelBuilder.Entity<Role>()
            .HasIndex(r => r.Name)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<UserRole>()
            .HasKey(ur => ur.UserRoleId);

        modelBuilder.Entity<UserRole>()
            .HasIndex(ur => new { ur.UserId, ur.RoleId })
            .IsUnique();

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Permission>()
            .HasKey(p => p.PermissionId);

        modelBuilder.Entity<Permission>()
            .HasIndex(p => p.Code)
            .IsUnique();

        modelBuilder.Entity<RolePermission>()
            .HasKey(rp => new { rp.RoleId, rp.PermissionId });

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Role)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(rp => rp.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Permission>().HasData(
            new Permission
            {
                PermissionId = 1,
                Code = "Employees.View",
                Name = "Ver empleados",
                Description = "Permite consultar empleados",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new Permission
            {
                PermissionId = 2,
                Code = "Employees.Create",
                Name = "Crear empleados",
                Description = "Permite crear empleados",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new Permission
            {
                PermissionId = 3,
                Code = "Employees.Update",
                Name = "Editar empleados",
                Description = "Permite actualizar empleados",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new Permission
            {
                PermissionId = 4,
                Code = "Employees.Delete",
                Name = "Eliminar empleados",
                Description = "Permite eliminar empleados",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new Permission
            {
                PermissionId = 5,
                Code = "Attendance.View",
                Name = "Ver asistencia",
                Description = "Permite consultar registros de asistencia",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new Permission
            {
                PermissionId = 6,
                Code = "Attendance.Register",
                Name = "Registrar asistencia",
                Description = "Permite registrar entradas y salidas",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new Permission
            {
                PermissionId = 7,
                Code = "Roles.Manage",
                Name = "Gestionar roles",
                Description = "Permite administrar roles del sistema",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new Permission
            {
                PermissionId = 8,
                Code = "Permissions.Manage",
                Name = "Gestionar permisos",
                Description = "Permite administrar permisos del sistema",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            }
        );

        modelBuilder.Entity<RolePermission>().HasData(
            new RolePermission { RoleId = 1, PermissionId = 1 },
            new RolePermission { RoleId = 1, PermissionId = 2 },
            new RolePermission { RoleId = 1, PermissionId = 3 },
            new RolePermission { RoleId = 1, PermissionId = 4 },
            new RolePermission { RoleId = 1, PermissionId = 5 },
            new RolePermission { RoleId = 1, PermissionId = 6 },
            new RolePermission { RoleId = 1, PermissionId = 7 },
            new RolePermission { RoleId = 1, PermissionId = 8 }
        );
    }
}