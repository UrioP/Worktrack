// WorkTrack.Api/Program.cs

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using WorkTrack.Api.Middleware;
using WorkTrack.Api.Security;
using WorkTrack.Application.Interfaces;
using WorkTrack.Application.Interfaces.Repositories;
using WorkTrack.Application.Services;
using WorkTrack.Infrastructure.Persistence;
using WorkTrack.Infrastructure.Repositories;
using WorkTrack.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();

builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Employees.View", policy =>
        policy.Requirements.Add(new PermissionRequirement("Employees.View")));

    options.AddPolicy("Employees.Create", policy =>
        policy.Requirements.Add(new PermissionRequirement("Employees.Create")));

    options.AddPolicy("Employees.Update", policy =>
        policy.Requirements.Add(new PermissionRequirement("Employees.Update")));

    options.AddPolicy("Employees.Delete", policy =>
        policy.Requirements.Add(new PermissionRequirement("Employees.Delete")));

    options.AddPolicy("Attendance.View", policy =>
        policy.Requirements.Add(new PermissionRequirement("Attendance.View")));

    options.AddPolicy("Attendance.Register", policy =>
        policy.Requirements.Add(new PermissionRequirement("Attendance.Register")));

    options.AddPolicy("Roles.Manage", policy =>
        policy.Requirements.Add(new PermissionRequirement("Roles.Manage")));

    options.AddPolicy("Permissions.Manage", policy =>
        policy.Requirements.Add(new PermissionRequirement("Permissions.Manage")));
});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "WorkTrack.Api",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Pega solamente el token JWT, sin escribir Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();