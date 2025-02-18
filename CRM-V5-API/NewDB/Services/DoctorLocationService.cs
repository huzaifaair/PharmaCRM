using AutoMapper;
using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Entities;
using CRM_V5_API.NewDB.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Services
{
    public class DoctorLocationService
    {
        private readonly IDoctorLocationRepository _repository;
        private readonly IMapper _mapper;

        public DoctorLocationService(IDoctorLocationRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorLocationDto>> GetAllDoctorLocationsAsync()
        {
            var locations = await _repository.GetAllAsync();
            return locations.Select(location => _mapper.Map<DoctorLocationDto>(location));
        }

        public async Task<DoctorLocationDto?> GetDoctorLocationByIdAsync(int id)
        {
            var location = await _repository.GetByIdAsync(id);
            return location != null ? _mapper.Map<DoctorLocationDto>(location) : null;
        }

        public async Task AddDoctorLocationAsync(DoctorLocationDto doctorLocationDto)
        {
            var doctorLocation = _mapper.Map<DoctorLocation>(doctorLocationDto);
            await _repository.AddAsync(doctorLocation);
        }

        public async Task UpdateDoctorLocationAsync(int id, DoctorLocationDto doctorLocationDto)
        {
            var existingLocation = await _repository.GetByIdAsync(id);
            if (existingLocation != null)
            {
                _mapper.Map(doctorLocationDto, existingLocation);
                await _repository.UpdateAsync(existingLocation);
            }
        }

        public async Task DeleteDoctorLocationAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
