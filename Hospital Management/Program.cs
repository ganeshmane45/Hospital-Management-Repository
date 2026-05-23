using Hospital_Management.Data;
using Hospital_Management.Helper;
using Hospital_Management.Repository.Defination;
using Hospital_Management.Repository.Implementation;
using Hospital_Management.Service.Defination;
using Hospital_Management.Service.Implementation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var builder =WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddDbContext<HospitalDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));
builder.Services.AddScoped(typeof(IHospitalRepository<>),typeof(HospitalRepository<>));
builder.Services.AddScoped<IHospitalService, HospitalService>();
builder.Services.AddScoped<IStaffService, StaffService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<JWTService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options
    .TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer =
                true,

            ValidateAudience =
                true,

            ValidateLifetime =
                true,

            ValidateIssuerSigningKey =
                true,

            ValidIssuer =
                builder.Configuration
                ["Jwt:Issuer"],

            ValidAudience =
                builder.Configuration
                ["Jwt:Audience"],

            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8
                    .GetBytes(
                        builder.Configuration
                        ["Jwt:Key"]))
        };
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("All",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.UseCors("All");

app.MapControllers();

app.Run();