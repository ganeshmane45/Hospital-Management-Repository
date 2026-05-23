using Hospital_Management.DTO;
using Hospital_Management.Helper.MallManagementSystem.Helper;
using Hospital_Management.Models;
using Hospital_Management.Service.Defination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HospitalController : ControllerBase
    {
        private readonly IHospitalService service;

        public HospitalController(IHospitalService service)
        {
            this.service = service;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] HospitalDTO dto)
        {
            Hospital hospital = new Hospital()
            {
                HospitalName = dto.HospitalName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Password = dto.Password,
                ConfirmPassword = dto.ConfirmPassword,
                Pincode = dto.Pincode,
                Address = dto.Address,
                AlternatePhoneNumber = dto.AlternatePhoneNumber,
                AmbulanceAvailable = dto.AmbulanceAvailable,
                EmergencyAvailable = dto.EmergencyAvailable,
                State = dto.State,
                City = dto.City,
                CreatedDate = dto.CreatedDate,
                HospitalType = dto.HospitalType,
                IsActive = dto.IsActive,
                IsApproved = dto.IsApproved,
                Description = dto.Description,
                LicenseNumber = dto.LicenseNumber,
                LogoUrl = dto.LogoUrl,
                RegistrationNumber = dto.RegistrationNumber,
                Website = dto.Website
            };

            bool result = await service.RegisterHospitalAsync(hospital);
            return result ? Ok(ApiResponse<Hospital>.Success("Hospital Details Registered Successfully", hospital))
                          : BadRequest(ApiResponse<string>.Failed("Hospital Details Not Registered"));
        }


        [HttpPost("Login")]
        public async Task<IActionResult> LogIn([FromBody] LogInHospitalDto dto)
        {
            string token = await service.LogInHospitalAsync(dto.Email, dto.Password);

            return token != null
                ? Ok(ApiResponse<object>.Success("Hospital Login Successfully",
                    new
                    {
                        Token = token
                    }))
                : BadRequest(ApiResponse<string>.Failed("Hospital Login Failed"));
        }


        [Authorize(Roles = "Hospital")]
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] HospitalDTO dto)
        {
            Hospital hospital = new Hospital()
            {
                HospitalName = dto.HospitalName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Password = dto.Password,
                ConfirmPassword = dto.ConfirmPassword,
                Pincode = dto.Pincode,
                Address = dto.Address,
                AlternatePhoneNumber = dto.AlternatePhoneNumber,
                AmbulanceAvailable = dto.AmbulanceAvailable,
                EmergencyAvailable = dto.EmergencyAvailable,
                State = dto.State,
                City = dto.City,
                CreatedDate = dto.CreatedDate,
                HospitalType = dto.HospitalType,
                IsActive = dto.IsActive,
                IsApproved = dto.IsApproved,
                Description = dto.Description,
                LicenseNumber = dto.LicenseNumber,
                LogoUrl = dto.LogoUrl,
                RegistrationNumber = dto.RegistrationNumber,
                Website = dto.Website
            };

            bool result = await service.UpdateHospitalAsync(id, hospital);
            return result ? Ok(ApiResponse<Hospital>.Success("Hospital Details Updated Successfully", hospital))
                          : BadRequest(ApiResponse<string>.Failed("Hospital Details Not Updated"));
        }


        [Authorize(Roles = "Hospital")]
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool result = await service.DeleteHospitalAsync(id);
            return result ? Ok(ApiResponse<string>.Success("Hospital Details Deleted Successfully"))
                          : BadRequest(ApiResponse<string>.Failed("Hospital Details Not Deleted"));
        }


        [Authorize(Roles = "Hospital")]
        [HttpGet("GetBy/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            Hospital result = await service.GetHospitalByIdAsync(id);
            return result != null ? Ok(ApiResponse<Hospital>.Success("Hospital Details Fetched Successfully", result))
                                  : BadRequest(ApiResponse<string>.Failed("Hospital Details Not Fetched"));
        }


        [Authorize(Roles = "Hospital")]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            IList<Hospital> result = await service.GetAllHospitalAsync();
            return result != null ? Ok(ApiResponse<IList<Hospital>>.Success("Hospital Details Fetched Successfully", result))
                                  : BadRequest(ApiResponse<string>.Failed("Hospital Details Not Fetched"));
        }

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDTO dto)
        {
            bool result = await service.ForgotPasswordAsync(dto.Email);

            return result ? Ok(ApiResponse<string>.Success("Reset link sent to email"))
                          : BadRequest(ApiResponse<string>.Failed("Email not found"));
        }

        [HttpPost("ResetPassword/{token}")]
        public async Task<IActionResult> ResetPassword(string token,[FromBody] ResetPasswordDTO dto)
        {
            bool result = await service.ResetPasswordAsync(token,dto);

            return result ? Ok(ApiResponse<string>.Success("Password reset successfully"))
                          : BadRequest(ApiResponse<string>.Failed("Password reset failed"));
        }
    }
}