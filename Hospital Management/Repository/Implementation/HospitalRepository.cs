using Hospital_Management.Data;
using Hospital_Management.Models;
using Hospital_Management.Repository.Defination;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management.Repository.Implementation
{
    public class HospitalRepository<T> : IHospitalRepository<T> where T : BaseEntity
    {
        private readonly HospitalDbContext db;
        private readonly DbSet<T> dbset;

        public HospitalRepository(HospitalDbContext db)
        {
            this.db = db;
            this.dbset = db.Set<T>();
        }
        public async Task<T> AddAsync(T entity)
        {
            var result = await dbset.AddAsync(entity);
            await SaveAsync();
            return result.Entity;
        }

        public async Task<T> DeleteAsync(T entity)
        {
            var result = dbset.Remove(entity);
            await SaveAsync();
            return result.Entity;
        }

        public async Task<IList<T>> GetAllAsync()
        {
            return await dbset.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await dbset.FirstOrDefaultAsync(dbset => dbset.Id == id);
        }

        public async Task<T> GetByEmailAsync(string email)
        {
            return await dbset.FirstOrDefaultAsync(dbset => dbset.Email == email);
        }

        public async Task<bool> SaveAsync()
        {
            return await db.SaveChangesAsync() > 0;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            var result = dbset.Update(entity);
            await SaveAsync();
            return result.Entity;
        }
    }
}
