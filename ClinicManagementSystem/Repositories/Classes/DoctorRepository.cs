using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Repositories.Classes
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        private readonly ClinicDbContext _dbContext;

        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
        {
            return await _dbContext.Doctors.Include(D => D.Clinic)
                                           .AsNoTracking()
                                           .ToListAsync(ct);
        }

        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Doctors.Include(D => D.Clinic)
                                           .FirstOrDefaultAsync(D => D.Id == id, ct);
        }
    }
}
