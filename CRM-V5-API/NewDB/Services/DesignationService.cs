using AutoMapper;
using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Entities;
using CRM_V5_API.NewDB.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Services
{
    public class DesignationService
    {
        private readonly IDesignationRepository _designationRepository;
        private readonly IMapper _mapper;

        public DesignationService(IDesignationRepository designationRepository, IMapper mapper)
        {
            _designationRepository = designationRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DesignationDto>> GetAllDesignationsAsync()
        {
            var designations = await _designationRepository.GetAllAsync();
            return designations.Select(designation => _mapper.Map<DesignationDto>(designation));
        }

        public async Task<DesignationDto?> GetDesignationByIdAsync(int id)
        {
            var designation = await _designationRepository.GetByIdAsync(id);
            return designation != null ? _mapper.Map<DesignationDto>(designation) : null;
        }

        public async Task AddDesignationAsync(DesignationDto designationDto)
        {
            var designation = _mapper.Map<Designation>(designationDto);
            await _designationRepository.AddAsync(designation);
        }

        public async Task UpdateDesignationAsync(int id, DesignationDto designationDto)
        {
            var existingDesignation = await _designationRepository.GetByIdAsync(id);
            if (existingDesignation != null)
            {
                _mapper.Map(designationDto, existingDesignation);
                await _designationRepository.UpdateAsync(existingDesignation);
            }
        }

        public async Task DeleteDesignationAsync(int id)
        {
            await _designationRepository.DeleteAsync(id);
        }
    }
}
