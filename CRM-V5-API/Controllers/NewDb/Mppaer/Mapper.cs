using AutoMapper;
using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Entities;

namespace CRM_V5_API.Controllers.NewDb.Mppaer
{
    public class Mapper : Profile
    {

        public Mapper()
        {
            // Map from Form to FormDto
            CreateMap<Form, FormDto>().ReverseMap();
            CreateMap<FormSubmission, FormSubmissionDto>().ReverseMap();
            CreateMap<FormSubmissionData, FormSubmissionDataDto>().ReverseMap();
            CreateMap<Field, FieldDto>().ReverseMap();
            CreateMap<Doctor, DoctorDto>().ReverseMap();
            CreateMap<Qualification, QualificationDto>().ReverseMap();
            CreateMap<Classification, ClassificationDto>().ReverseMap();
            CreateMap<Designation, DesignationDto>().ReverseMap();
            CreateMap<Speciality, SpecialityDto>().ReverseMap();
            CreateMap<DoctorLocation, DoctorLocationDto>().ReverseMap();









        }
    }
}
