using Hospital_Management.DTO;
using Hospital_Management.Models;

namespace Hospital_Management.Service.Defination
{
    public interface IStaffService
    {
        Task<bool> RegisterStaffAsync(Staff staff);

        Task<string> LogInStaffAsync(string email, string password);

        Task<bool> UpdateStaffAsync(int id, Staff staff);

        Task<bool> DeleteStaffAsync(int id);

        Task<Staff> GetStaffByIdAsync(int id);

        Task<IList<Staff>> GetAllStaffAsync();

        Task<bool> ForgotPasswordAsync(string email);

        Task<bool> ResetPasswordAsync(string token, ResetPasswordDTO dto);
    }
}
