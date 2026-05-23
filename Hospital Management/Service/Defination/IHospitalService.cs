using Hospital_Management.DTO;
using Hospital_Management.Models;

namespace Hospital_Management.Service.Defination
{
    public interface IHospitalService
    {
        Task<bool> RegisterHospitalAsync(Hospital hospital);

        Task<string> LogInHospitalAsync(string email, string password);

        Task<bool> UpdateHospitalAsync(int id, Hospital hospital);

        Task<bool> DeleteHospitalAsync(int id);

        Task<Hospital> GetHospitalByIdAsync(int id);

        Task<IList<Hospital>> GetAllHospitalAsync();

        Task<bool> ForgotPasswordAsync(string email);

        Task<bool> ResetPasswordAsync(string token, ResetPasswordDTO dto);
    }
}