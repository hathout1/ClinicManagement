using AutoMapper;
using ClinicManagementSystem.DTOs.Doctors;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepo;
        private readonly IGenericRepository<Clinic> _clinicRepo;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepo, IGenericRepository<Clinic> clinicRepo, IMapper mapper)
        {
            _doctorRepo = doctorRepo;
            _clinicRepo = clinicRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepo.GetAllWithClinicAsync(ct);

            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepo.GetByIdWithClinicAsync(id, ct);
            if (doctor is null)
                return null;

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto?> CreateAsync(CreateDoctorDto model, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(model.ClinicId, ct);
            if (clinic is null)
                return null;

            var doctor = _mapper.Map<Doctor>(model);
            doctor.Clinic = clinic;

            await _doctorRepo.AddAsync(doctor, ct);

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto model, CancellationToken ct = default)
        {
            var doctor = await _doctorRepo.GetByIdWithClinicAsync(id, ct);
            if (doctor is null)
                return false;

            var clinic = await _clinicRepo.GetByIdAsync(model.ClinicId, ct);
            if (clinic is null)
                return false;

            _mapper.Map(model, doctor);
            doctor.Clinic = clinic;
            return await _doctorRepo.UpdateAsync(doctor, ct) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepo.GetByIdAsync(id, ct);
            if (doctor is null)
                return false;

            return await _doctorRepo.DeleteAsync(doctor, ct) > 0;
        }
    }
}
