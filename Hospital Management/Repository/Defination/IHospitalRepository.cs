using Hospital_Management.Models;

namespace Hospital_Management.Repository.Defination
{
    public interface IHospitalRepository<T> where T : BaseEntity
    {
        public Task<T> GetByEmailAsync(string email);
        public Task<T> AddAsync(T entity);
        public Task<T> UpdateAsync(T entity);
        public Task<T> DeleteAsync(T entity);
        public Task<T> GetByIdAsync(int id);
        public Task<IList<T>> GetAllAsync();
        public Task<bool> SaveAsync();
    }
}
