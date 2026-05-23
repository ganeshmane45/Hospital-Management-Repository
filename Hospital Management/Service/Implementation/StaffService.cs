using Hospital_Management.DTO;
using Hospital_Management.Helper;
using Hospital_Management.Models;
using Hospital_Management.Repository.Defination;
using Hospital_Management.Service.Defination;

namespace Hospital_Management.Service.Implementation
{
    public class StaffService : IStaffService
    {
        private readonly IHospitalRepository<Staff> repository;
        private readonly IEmailService emailService;
        private readonly JWTService jWTService;

        public StaffService(IHospitalRepository<Staff> repository, IEmailService emailService, JWTService jWTService)
        {
            this.repository = repository;
            this.emailService = emailService;
            this.jWTService = jWTService;
        }



        public async Task<bool> DeleteStaffAsync(int id)
        {
            Staff result = await repository.GetByIdAsync(id);
            if (result == null)
            {
                return false;
            }

            await repository.DeleteAsync(result);
            return true;
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            Staff staff = await repository.GetByEmailAsync(email);

            if (staff == null)
            {
                return false;
            }

            string token = Guid.NewGuid().ToString();

            staff.ResetPasswordToken = token;
            staff.ResetPasswordExpiry = DateTime.UtcNow.AddMinutes(10);

            await repository.UpdateAsync(staff);

            string resetLink = $"https://localhost:4200/reset-password?token={token}&email={staff.Email}";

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

            await emailService.SendEmailAsync(staff.Email, subject, body);
            return true;
        }

        public async Task<IList<Staff>> GetAllStaffAsync()
        {
            return await repository.GetAllAsync();
        }

        public async Task<Staff> GetStaffByIdAsync(int id)
        {
            return await repository.GetByIdAsync(id);
        }

        public async Task<string> LogInStaffAsync(string email, string password)
        {
            Staff result = await repository.GetByEmailAsync(email);



            if (result == null)
            {
                return null;
            }

            
            bool valid = EncodePassword.Check(password, result.Password);

            if (!valid)
            {
                return null;
            }


            string token = jWTService.GenerateToken(result.Id, result.Email, "Staff");

            return token;
        }

        public async Task<bool> RegisterStaffAsync(Staff staff)
        {
            Staff result = await repository.GetByEmailAsync(staff.Email);

            if (result != null)
            {
                return false;
            }

            if (staff.Password != staff.ConfirmPassword)
            {
                return false;
            }

            staff.Password = EncodePassword.Hash(staff.Password);
            staff.JoiningDate = DateTime.UtcNow;

            await repository.AddAsync(staff);


            string subject = $@"Staff Registration Successful {staff.Hospital}";

            string body = $@"
            <h2>
            Welcome
            {staff.FullName}
            </h2>

            <p>
            Your hospital registration
            has been completed
            successfully with role : {staff.Role} and password : {staff.ConfirmPassword}.
            </p>

            <p>
            Your account is
            under approval.
            </p>

            <p>
            Thank you for
            registering with us.
            </p>";

            await emailService.SendEmailAsync(staff.Email, subject, body);

            return true;

        }

        public async Task<bool> ResetPasswordAsync(string token, ResetPasswordDTO dto)
        {
            Staff staff = await repository.GetByEmailAsync(dto.Email);

            if (staff == null)
            {
                return false;
            }


            if (string.IsNullOrEmpty(staff.ResetPasswordToken) || staff.ResetPasswordToken != token)
            {
                return false;
            }


            if (staff.ResetPasswordExpiry == null || staff.ResetPasswordExpiry < DateTime.UtcNow)
            {
                return false;
            }


            if (dto.NewPassword != dto.ConfirmPassword)
            {
                return false;
            }


            staff.Password = EncodePassword.Hash(dto.NewPassword);


            staff.ResetPasswordToken = null;
            staff.ResetPasswordExpiry = null;

            await repository.UpdateAsync(staff);

            return true;
        }

        public async Task<bool> UpdateStaffAsync(int id, Staff staff)
        {
            Staff result = await repository.GetByIdAsync(id);
            if (result == null)
            {
                return false;
            }

            result.FullName = staff.FullName;
            result.Email = staff.Email;
            result.Salary = staff.Salary;
            result.Role = staff.Role;
            result.PhoneNumber = staff.PhoneNumber;
            result.Password = staff.Password;
            result.Department = staff.Department;
            result.UpdatedDate = DateTime.UtcNow;
            result.IsAvailable = staff.IsAvailable;
            result.Password = EncodePassword.Hash(staff.Password);
            result.ConfirmPassword = staff.ConfirmPassword;

            await repository.UpdateAsync(result);

            string subject = "Hospital Updated Successful";

            string body = $@"
            <h2>
            Welcome
            {staff.FullName}
            </h2>

            <p>
            Your  Updation
            has been completed
            successfully with your role : {staff.Role} password : {result.ConfirmPassword}.
            </p>

            <p>
            Your account is
             approved.
            </p>

            <p>
            Thank you for
            connecting  with us.
            </p>";

            await emailService.SendEmailAsync(staff.Email, subject, body);


            return true;
        }
    }
}
