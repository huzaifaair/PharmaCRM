using AutoMapper;
using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Entities;
using CRM_V5_API.NewDB.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Services
{
    public class ClassificationService
    {
        private readonly IClassificationRepository _classificationRepository;
        private readonly IMapper _mapper;

        public ClassificationService(IClassificationRepository classificationRepository, IMapper mapper)
        {
            _classificationRepository = classificationRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ClassificationDto>> GetAllClassificationsAsync()
        {
            var classifications = await _classificationRepository.GetAllAsync();
            return classifications.Select(classification => _mapper.Map<ClassificationDto>(classification));
        }

        public async Task<ClassificationDto?> GetClassificationByIdAsync(int id)
        {
            var classification = await _classificationRepository.GetByIdAsync(id);
            return classification != null ? _mapper.Map<ClassificationDto>(classification) : null;
        }

        public async Task AddClassificationAsync(ClassificationDto classificationDto)
        {
            var classification = _mapper.Map<Classification>(classificationDto);
            await _classificationRepository.AddAsync(classification);
        }

        public async Task UpdateClassificationAsync(int id, ClassificationDto classificationDto)
        {
            var existingClassification = await _classificationRepository.GetByIdAsync(id);
            if (existingClassification != null)
            {
                _mapper.Map(classificationDto, existingClassification);
                await _classificationRepository.UpdateAsync(existingClassification);
            }
        }

        public async Task DeleteClassificationAsync(int id)
        {
            await _classificationRepository.DeleteAsync(id);
        }
    }
}
