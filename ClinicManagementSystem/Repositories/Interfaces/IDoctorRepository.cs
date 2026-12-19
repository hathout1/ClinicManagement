using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Repositories.Interfaces
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default);
        Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default);
    }
}
