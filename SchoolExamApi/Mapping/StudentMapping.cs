using AutoMapper;
using SchoolExam.DtoLayer.StudentDto;
using SchoolExam.EntityLayer.Entities;

namespace SchoolExamApi.Mapping
{
    public class StudentMapping : Profile
    {
        public StudentMapping()
        {
            CreateMap<Student, CreateStudentDto>().ReverseMap();
            CreateMap<Student, UpdateStudentDto>().ReverseMap();
            CreateMap<Student, GetStudentDto>().ReverseMap();
            CreateMap<Student, ResultStudentDto>().ReverseMap();
        }
    }
}
