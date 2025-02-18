using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Entities;
using CRM_V5_API.NewDB.Repositories;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Services
{
    public class QualificationService
    {
        private readonly IQualificationRepository _qualificationRepository;
        private readonly IMapper _mapper;

        public QualificationService(IQualificationRepository qualificationRepository, IMapper mapper)
        {
            _qualificationRepository = qualificationRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<QualificationDto>> GetAllQualificationsAsync()
        {
            var qualifications = await _qualificationRepository.GetAllAsync();
            return qualifications.Select(_mapper.Map<QualificationDto>);
        }

        public async Task<QualificationDto?> GetQualificationByIdAsync(int id)
        {
            var qualification = await _qualificationRepository.GetByIdAsync(id);
            return qualification != null ? _mapper.Map<QualificationDto>(qualification) : null;
        }

        public async Task AddQualificationAsync(QualificationDto qualificationDto)
        {
            var qualification = _mapper.Map<Qualification>(qualificationDto);
            await _qualificationRepository.AddAsync(qualification);
        }

        public async Task UpdateQualificationAsync(int id, QualificationDto qualificationDto)
        {
            var existingQualification = await _qualificationRepository.GetByIdAsync(id);
            if (existingQualification != null)
            {
                _mapper.Map(qualificationDto, existingQualification);
                await _qualificationRepository.UpdateAsync(existingQualification);
            }
        }

        public async Task DeleteQualificationAsync(int id)
        {
            await _qualificationRepository.DeleteAsync(id);
        }
    }
}
