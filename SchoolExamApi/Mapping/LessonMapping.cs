using AutoMapper;
using SchoolExam.DtoLayer.LessonDto;
using SchoolExam.EntityLayer.Entities;

namespace SchoolExamApi.Mapping
{
    public class LessonMapping : Profile
    {
        public LessonMapping()
        {
            CreateMap<Lesson, CreateLessonDto>().ReverseMap();
            CreateMap<Lesson, UpdateLessonDto>().ReverseMap();
            CreateMap<Lesson, GetLessonDto>().ReverseMap();
            CreateMap<Lesson, ResultLessonDto>().ReverseMap();
        }
    }
}