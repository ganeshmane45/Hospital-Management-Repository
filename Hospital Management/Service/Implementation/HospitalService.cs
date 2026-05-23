using System.IdentityModel.Tokens.Jwt;
using Hospital_Management.DTO;
using Hospital_Management.Helper;
using Hospital_Management.Models;
using Hospital_Management.Repository.Defination;
using Hospital_Management.Service.Defination;

namespace Hospital_Management.Service.Implementation
{
    public class HospitalService : IHospitalService
    {
        private readonly IHospitalRepository<Hospital> repo;

        private readonly IEmailService emailService;

        private readonly JWTService JWTService;

        public HospitalService(IHospitalRepository<Hospital> repo, IEmailService emailService, JWTService jwtHelper)
        {
            this.repo = repo;
            this.emailService = emailService;
            this.JWTService = jwtHelper;
        }


        public async Task<bool> RegisterHospitalAsync(Hospital hospital)
        {
            Hospital result = await repo.GetByEmailAsync(hospital.Email);


            if (result != null)
            {
                return false;
            }


            if (hospital.Password != hospital.ConfirmPassword)
            {
                return false;
            }


            hospital.Password = EncodePassword.Hash(hospital.Password);

            hospital.CreatedDate = DateTime.UtcNow;


            await repo.AddAsync(hospital);


            string subject = "Hospital Registration Successful";

            string body = $@"
            <h2>
            Welcome {hospital.HospitalName}
            </h2>

            <p>
                Your hospital registration has been completed successfully.
                <br><br>

                <b>Email:</b> {hospital.Email}
                <br>

                <b>Password:</b> {hospital.ConfirmPassword}
            </p>

            <p>
                Your account is under approval.
            </p>

            <p>
                Thank you for registering with us.
            </p>";



            await emailService.SendEmailAsync(hospital.Email, subject, body);

            return true;
        }


        public async Task<string> LogInHospitalAsync(string email, string password)
        {
            Hospital result = await repo.GetByEmailAsync(email);


            if (result == null)
            {
                return null;
            }


            bool valid = EncodePassword.Check(password, result.Password);

            if (!valid)
            {
                return null;
            }





            string token = JWTService.GenerateToken(result.Id, result.Email, "Hospital");

            return token;
        }


        public async Task<IList<Hospital>> GetAllHospitalAsync()
        {
            return await repo.GetAllAsync();
        }


        public async Task<Hospital> GetHospitalByIdAsync(int id)
        {
            return await repo.GetByIdAsync(id);
        }


        public async Task<bool> UpdateHospitalAsync(int id, Hospital hospital)
        {
            Hospital result = await repo.GetByIdAsync(id);

            if (result == null)
            {
                return false;
            }

            result.HospitalName = hospital.HospitalName;

            result.PhoneNumber = hospital.PhoneNumber;

            result.AlternatePhoneNumber = hospital.AlternatePhoneNumber;

            result.RegistrationNumber = hospital.RegistrationNumber;

            result.Email = hospital.Email;

            result.LicenseNumber = hospital.LicenseNumber;

            result.HospitalType = hospital.HospitalType;

            result.Address = hospital.Address;

            result.City = hospital.City;

            result.State = hospital.State;

            result.Pincode = hospital.Pincode;

            result.Website = hospital.Website;

            result.Description = hospital.Description;

            result.Password = EncodePassword.Hash(hospital.Password);

            result.ConfirmPassword = hospital.ConfirmPassword;

            result.LogoUrl = hospital.LogoUrl;

            result.EmergencyAvailable = hospital.EmergencyAvailable;

            result.AmbulanceAvailable = hospital.AmbulanceAvailable;

            result.UpdatedDate = DateTime.UtcNow;

            result.IsActive = hospital.IsActive;

            result.IsApproved = hospital.IsApproved;

            await repo.UpdateAsync(result);


            string subject = "Hospital Updated Successfully";

            string body = $@"
            <h2>
                Welcome {hospital.HospitalName}
            </h2>

            <p>
                Your hospital details have been updated successfully.
                <br><br>

                <b>Email:</b> {hospital.Email}
                <br>

                <b>Password:</b> {hospital.ConfirmPassword}

                <b>Status:</b> Approved
            </p>

            <p>
                Your account is approved.
            </p>

            <p>
                Thank you for connecting with us.
            </p>";
            await emailService.SendEmailAsync(hospital.Email, subject, body);


            return true;
        }


        public async Task<bool> DeleteHospitalAsync(int id)
        {
            Hospital result = await repo.GetByIdAsync(id);

            if (result == null)
            {
                return false;
            }

            await repo.DeleteAsync(result);

            return true;
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            Hospital hospital = await repo.GetByEmailAsync(email);

            if (hospital == null)
            {
                return false;
            }

            string token = Guid.NewGuid().ToString();

            hospital.ResetPasswordToken = token;

            hospital.ResetPasswordExpiry = DateTime.UtcNow.AddMinutes(10);

            await repo.UpdateAsync(hospital);

            string resetLink = $"https://localhost:4200/reset-password?token={token}&email={hospital.Email}";

            string subject = "Reset Password";

            string body = $@"
            <h2>Password Reset</h2>

            <p>Click below link to reset password</p>

            <a href='{resetLink}'>
            Reset Password
            </a>

            <p>
            Link expires in 10 minutes.
            </p>";

            await emailService.SendEmailAsync(hospital.Email, subject, body);

            return true;
        }


        public async Task<bool> ResetPasswordAsync(string token,ResetPasswordDTO dto)
        {
            Hospital hospital =await repo.GetByEmailAsync(dto.Email);

            if (hospital == null)
            {
                return false;
            }

            
            if (string.IsNullOrEmpty( hospital.ResetPasswordToken) ||hospital.ResetPasswordToken != token)
            {
                return false;
            }

            
            if (hospital.ResetPasswordExpiry == null ||hospital.ResetPasswordExpiry < DateTime.UtcNow)
            {
                return false;
            }

            
            if (dto.NewPassword != dto.ConfirmPassword)
            {
                return false;
            }

            
            hospital.Password = EncodePassword.Hash(dto.NewPassword);

            
            hospital.ResetPasswordToken = null;
            hospital.ResetPasswordExpiry = null;

            await repo.UpdateAsync(hospital);

            return true;
        }
    }

}