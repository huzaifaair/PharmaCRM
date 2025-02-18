using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Entities;
using CRM_V5_API.NewDB.Repositories;
using AutoMapper;

namespace CRM_V5_API.NewDB.Services
{
    public class DoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync()
        {
            var doctors = await _doctorRepository.GetAllAsync();
            return doctors.Select(MapDoctorToDto);
        }

        public async Task<DoctorDto?> GetDoctorByIdAsync(int id)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id);
            return doctor != null ? MapDoctorToDto(doctor) : null;
        }

        public async Task AddDoctorAsync(DoctorDto doctorDto)
        {
            var doctor = _mapper.Map<Doctor>(doctorDto);
            await _doctorRepository.AddAsync(doctor);
        }

        public async Task UpdateDoctorAsync(int id, DoctorDto doctorDto)
        {
            var existingDoctor = await _doctorRepository.GetByIdAsync(id);
            if (existingDoctor != null)
            {
                _mapper.Map(doctorDto, existingDoctor);
                await _doctorRepository.UpdateAsync(existingDoctor);
            }
        }

        public async Task DeleteDoctorAsync(int id)
        {
            await _doctorRepository.DeleteAsync(id);
        }

        // Helper method to map Doctor entity to DoctorDto
        private DoctorDto MapDoctorToDto(Doctor doctor)
        {
            var dto = _mapper.Map<DoctorDto>(doctor);

            dto.BusinessCards = doctor.DoctorAttachments
                .Where(a => a.AttachmentType == "BusinessCard")
                .Select(a => _mapper.Map<DoctorAttachmentDto>(a))
                .ToList();

            dto.ClinicCards = doctor.DoctorAttachments
                .Where(a => a.AttachmentType == "ClinicCard")
                .Select(a => _mapper.Map<DoctorAttachmentDto>(a))
                .ToList();

            return dto;
        }
    }
}
    