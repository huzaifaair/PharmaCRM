using AutoMapper;
using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Entities;
using CRM_V5_API.NewDB.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Services
{
    public class SpecialityService
    {
        private readonly ISpecialityRepository _specialityRepository;
        private readonly IMapper _mapper;

        public SpecialityService(ISpecialityRepository specialityRepository, IMapper mapper)
        {
            _specialityRepository = specialityRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SpecialityDto>> GetAllSpecialitiesAsync()
        {
            var specialities = await _specialityRepository.GetAllAsync();
            return specialities.Select(speciality => _mapper.Map<SpecialityDto>(speciality));
        }

        public async Task<SpecialityDto?> GetSpecialityByIdAsync(int id)
        {
            var speciality = await _specialityRepository.GetByIdAsync(id);
            return speciality != null ? _mapper.Map<SpecialityDto>(speciality) : null;
        }

        public async Task AddSpecialityAsync(SpecialityDto specialityDto)
        {
            var speciality = _mapper.Map<Speciality>(specialityDto);
            await _specialityRepository.AddAsync(speciality);
        }

        public async Task UpdateSpecialityAsync(int id, SpecialityDto specialityDto)
        {
            var existingSpeciality = await _specialityRepository.GetByIdAsync(id);
            if (existingSpeciality != null)
            {
                _mapper.Map(specialityDto, existingSpeciality);
                await _specialityRepository.UpdateAsync(existingSpeciality);
            }
        }

        public async Task DeleteSpecialityAsync(int id)
        {
            await _specialityRepository.DeleteAsync(id);
        }
    }
}
