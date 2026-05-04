using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolExam.BusinessLayer.Abstract;
using SchoolExam.DtoLayer.ExamDto;
using SchoolExam.DtoLayer.LessonDto;
using SchoolExam.EntityLayer.Entities;

namespace SchoolExamApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamController : ControllerBase
    {
        private readonly IExamService _examService;
        private readonly ILessonService _lessonService;
        private readonly IStudentService _studentService;
        private readonly IMapper _mapper;

        public ExamController(IExamService examService, ILessonService lessonService, IStudentService studentService, IMapper mapper)
        {
            _examService = examService;
            _lessonService = lessonService;
            _studentService = studentService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult ExamList()
        {
            var exams = _examService.TGetExamsWithStudents();
            var dtoExams = exams.Select(x => new ResultExamDto
            {
                LessonCode = x.LessonCode,
                StudentId = x.StudentId,
                StudentFullName =
                    x.Student.FirstName + " " +
                    x.Student.LastName,
                ExamDate = x.ExamDate,
                Score = x.Score

            }).ToList();

            return Ok(dtoExams);
        }

        [HttpPost]
        public IActionResult CreateExam(
        CreateExamDto createExamDto)
        {
            // LESSON CHECK

            var lesson = _lessonService.TGetById(createExamDto.LessonCode);

            if (lesson == null)
            {
                return BadRequest("Daxil edilən dərs kodu mövcud deyil.");
            }

            // STUDENT CHECK

            var student = _studentService.TGetById(createExamDto.StudentId);

            if (student == null)
            {
                return BadRequest("Daxil edilən şagird mövcud deyil.");
            }

            // DUPLICATE EXAM CHECK

            var exam = _examService.TGetListAll()
                .FirstOrDefault(x =>
                    x.LessonCode ==
                    createExamDto.LessonCode &&

                    x.StudentId ==
                    createExamDto.StudentId &&

                    x.ExamDate.Date ==
                    createExamDto.ExamDate.Date);

            if (exam != null)
            {
                return BadRequest("Bu şagird üçün həmin tarixdə bu imtahan artıq mövcuddur.");
            }

            var newExam = _mapper.Map<Exam>(createExamDto);

            _examService.TAdd(newExam);

            return Ok("İmtahan nəticəsi uğurla əlavə edildi.");
        }


        [HttpDelete]
        public IActionResult DeleteExam(string lessonCode, int studentId, DateTime examDate)
        {
            var exam = _examService.TGetListAll()
                .FirstOrDefault(x =>

                    x.LessonCode == lessonCode &&
                    x.StudentId == studentId &&
                    x.ExamDate == examDate);

            if (exam == null)
            {
                return NotFound("İmtahan tapılmadı.");
            }

            _examService.TDelete(exam);

            return Ok("İmtahan nəticəsi silindi.");
        }

        [HttpPut]
        public IActionResult UpdateExam(
            UpdateExamDto updateExamDto)
        {
            var exam = _examService.TGetListAll()
                .FirstOrDefault(x =>
                    x.LessonCode ==
                    updateExamDto.LessonCode &&
                    x.StudentId ==
                    updateExamDto.StudentId &&
                    x.ExamDate.Date ==
                    updateExamDto.ExamDate.Date);

            if (exam == null)
            {
                return NotFound("İmtahan tapılmadı.");
            }

            exam.Score = updateExamDto.Score;

            _examService.TUpdate(exam);

            return Ok("İmtahan uğurla yeniləndi.");
        }

        // GET BY COMPOSITE KEY
        // GET EXAM

        [HttpGet("GetExam")]
        public IActionResult GetExam(
            string lessonCode,
            int studentId,
            DateTime examDate)
        {
            var exam =
                _examService.TGetListAll()
                .FirstOrDefault(x =>

                    x.LessonCode == lessonCode &&
                    x.StudentId == studentId &&
                    x.ExamDate == examDate);

            if (exam == null)
            {
                return NotFound(
                    "İmtahan tapılmadı.");
            }

            var dtoExam =
                new UpdateExamDto
                {
                    LessonCode = exam.LessonCode,

                    StudentId = exam.StudentId,

                    ExamDate = exam.ExamDate,

                    Score = exam.Score
                };

            return Ok(dtoExam);
        }
    }
}
