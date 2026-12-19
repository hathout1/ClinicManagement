using ClinicManagementSystem.DTOs.Clinics;

namespace ClinicManagementSystem.Services.Interfaces
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default);
        Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ClinicDto> CreateAsync(CreateClinicDto model, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateClinicDto model, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto model, CancellationToken ct = default);
    }
}
