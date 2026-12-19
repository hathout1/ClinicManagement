using AutoMapper;
using ClinicManagementSystem.DTOs.Clinics;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepo;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepo, IMapper mapper)
        {
            _clinicRepo = clinicRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepo.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return null;

            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto model, CancellationToken ct = default)
        {
            var clinic = _mapper.Map<Clinic>(model);
            await _clinicRepo.AddAsync(clinic, ct);

            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto model, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            _mapper.Map(model, clinic);
            return await _clinicRepo.UpdateAsync(clinic, ct) > 0;
        }

        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto model, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            clinic.IsActive = model.IsActive;
            return await _clinicRepo.UpdateAsync(clinic, ct) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            return await _clinicRepo.DeleteAsync(clinic, ct) > 0;
        }
    }
}
