using AutoMapper;
using SchoolExam.DtoLayer.ExamDto;
using SchoolExam.EntityLayer.Entities;

namespace SchoolExamApi.Mapping
{
    public class ExamMapping : Profile
    {
        public ExamMapping()
        {
            CreateMap<Exam, CreateExamDto>().ReverseMap();
            CreateMap<Exam, UpdateExamDto>().ReverseMap();
            CreateMap<Exam, GetExamDto>().ReverseMap();
            CreateMap<Exam, ResultExamDto>().ReverseMap();
        }
    }
}