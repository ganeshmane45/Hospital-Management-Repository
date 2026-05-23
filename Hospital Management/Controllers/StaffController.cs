using Hospital_Management.DTO;
using Hospital_Management.Helper.MallManagementSystem.Helper;
using Hospital_Management.Models;
using Hospital_Management.Service.Defination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Hospital_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService service;

        public StaffController(IStaffService service)
        {
            this.service = service;
        }

        [Authorize(Roles = "Hospital")]
        [HttpPost("regesterStaff")]
        public async Task<IActionResult> Add([FromBody] StaffDTO dto)
        {
            Staff staff = new Staff()
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Password = dto.Password,
                ConfirmPassword = dto.ConfirmPassword,
                Department = dto.Department,
                Role = dto.Role,
                Salary = dto.Salary,
                IsAvailable = dto.IsAvailable,
                JoiningDate = dto.JoiningDate,
                HospitalId = dto.HospitalId,
            };

            bool result = await service.RegisterStaffAsync(staff);
            return result ? Ok(ApiResponse<Staff>.Success("Staff regestratered successfully", staff))
                          : BadRequest(ApiResponse<string>.Failed("Staff regestartion failed"));
        }

        [HttpPost("LoginStaff")]
        public async Task<IActionResult> LogIn([FromBody] StaffLogInDTO dto)
        {
            string token = await service.LogInStaffAsync(dto.Email, dto.Password);
            return token != null ? Ok(ApiResponse<object>.Success("Staff login successfully",
                            new
                            {
                                Token = token
                            }))
                            : BadRequest(ApiResponse<string>.Failed("Staff login failed"));
        }

        [Authorize(Roles = "Hospital")]
        [HttpPut("UpdateStaff")]
        public async Task<IActionResult> Update(int id, [FromBody] StaffDTO dto)
        {
            Staff staff = new Staff()
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Password = dto.Password,
                ConfirmPassword = dto.ConfirmPassword,
                Department = dto.Department,
                Role = dto.Role,
                Salary = dto.Salary,
                IsAvailable = dto.IsAvailable,
                JoiningDate = dto.JoiningDate,
                HospitalId = dto.HospitalId,
            };

            bool result = await service.UpdateStaffAsync(id, staff);
            return result ? Ok(ApiResponse<Staff>.Success("Staff updated successfully", staff))
                          : BadRequest(ApiResponse<string>.Failed("Staff updation failed"));
        }

        [Authorize(Roles = "Hospital,Staff")]
        [HttpGet("GetBy/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            Staff result = await service.GetStaffByIdAsync(id);
            return result != null ? Ok(ApiResponse<Staff>.Success("Staff details fetched successfully", result))
                          : BadRequest(ApiResponse<string>.Failed("Staff details not fetched"));
        }

        [Authorize(Roles = "Hospital")]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            IList<Staff> result = await service.GetAllStaffAsync();
            return result != null ? Ok(ApiResponse<IList<Staff>>.Success("Staff details fetched successfully", result))
                          : BadRequest(ApiResponse<string>.Failed("Staff details not fetched"));
        }

        [Authorize(Roles = "Hospital")]
        [HttpDelete("DeleteStaff/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool result = await service.DeleteStaffAsync(id);
            return result ? Ok(ApiResponse<Staff>.Success("Staff details deleted successfully"))
                          : BadRequest(ApiResponse<string>.Failed("Staff details not deleted"));
        }

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDTO dto)
        {
            bool result = await service.ForgotPasswordAsync(dto.Email);

            return result ? Ok(ApiResponse<string>.Success("Reset link sent to email"))
                          : BadRequest(ApiResponse<string>.Failed("Email not found"));
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(string token, [FromBody] ResetPasswordDTO dto)
        {
            bool result = await service.ResetPasswordAsync(token,dto);

            return result ? Ok(ApiResponse<string>.Success("Password reset successfully"))
                          : BadRequest(ApiResponse<string>.Failed("Password reset failed"));
        }
    }
}
