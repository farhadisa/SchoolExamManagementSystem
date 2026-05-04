using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SchoolExam.BusinessLayer.Abstract;
using SchoolExam.DtoLayer.StudentDto;
using SchoolExam.EntityLayer.Entities;

namespace SchoolExamApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;

        public StudentController(IStudentService studentService, IMapper mapper)
        {
            _studentService = studentService;
            _mapper = mapper;
        }

        // LIST
        [HttpGet]
        public IActionResult StudentList()
        {
            var students = _studentService.TGetListAll();

            var dtoStudents = _mapper.Map<List<ResultStudentDto>>(students);

            return Ok(dtoStudents);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            var student = _studentService.TGetById(id);

            if (student == null)
            {
                return NotFound("Bu ID-ə sahib şagird tapılmadı.");
            }

            var dtoStudent = _mapper.Map<UpdateStudentDto>(student);

            return Ok(dtoStudent);
        }

        // ADD
        [HttpPost]
        public IActionResult CreateStudent(
            CreateStudentDto createStudentDto)
        {
            var student = _mapper.Map<Student>(createStudentDto);

            _studentService.TAdd(student);

            return Ok("Şagird müvəffəqiyyətlə sistemə əlavə edildi.");
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _studentService.TGetById(id);

            if (student == null)
            {
                return NotFound("Bu ID-ə sahib şagird tapılmadı.");
            }

            _studentService.TDelete(student);

            return Ok("Şagird müvəffəqiyyətlə sistemdən silindi.");
        }

        // UPDATE
        [HttpPut]
        public IActionResult UpdateStudent(UpdateStudentDto updateStudentDto)
        {
            var student = _studentService.TGetById(updateStudentDto.StudentId);

            if (student == null)
            {
                return NotFound("Bu ID-ə sahib şagird tapılmadı.");
            }

            _mapper.Map(updateStudentDto, student);

            _studentService.TUpdate(student);

            return Ok("Şagird məlumatları müvəffəqiyyətlə yeniləndi.");
        }
    }
}