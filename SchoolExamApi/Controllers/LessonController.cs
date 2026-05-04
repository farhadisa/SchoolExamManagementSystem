using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolExam.BusinessLayer.Abstract;
using SchoolExam.DtoLayer.LessonDto;
using SchoolExam.EntityLayer.Entities;

namespace SchoolExamApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LessonController : ControllerBase
    {
        private readonly ILessonService _lessonService;
        private readonly IMapper _mapper;

        public LessonController(ILessonService lessonService, IMapper mapper)
        {
            _lessonService = lessonService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult LessonList()
        {
            var lessons = _lessonService.TGetListAll();
            var dtoLessons = _mapper.Map<List<ResultLessonDto>>(lessons);
            return Ok(dtoLessons);
        }

        [HttpPost]
        public IActionResult CreateLesson(CreateLessonDto createLessonDto)
        {
            // VALIDATION
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // EYNI KOD VARMI
            var existingLesson = _lessonService.TGetById(createLessonDto.LessonCode);

            if (existingLesson != null)
            {
                return BadRequest("Bu dərs kodu artıq mövcuddur.");
            }

            var lesson = _mapper.Map<Lesson>(createLessonDto);

            _lessonService.TAdd(lesson);

            return Ok("Dərs müvəffəqiyyətlə əlavə edildi.");
        }

        [HttpDelete("{lessonCode}")]
        public IActionResult DeleteLesson(string lessonCode)
        {
            var lesson = _lessonService.TGetById(lessonCode);

            if (lesson == null)
            {
                return NotFound("Bu koda sahib dərs tapılmadı.");
            }

            _lessonService.TDelete(lesson);

            return Ok("Dərs müvəffəqiyyətlə silindi.");
        }

        [HttpPut]
        public IActionResult UpdateLesson(UpdateLessonDto updateLessonDto)
        {
            // VALIDATION
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var lesson = _lessonService.TGetById(updateLessonDto.LessonCode);
            if (lesson == null)
            {
                return NotFound("Bu koda sahib dərs tapılmadı.");
            }
            lesson.LessonName = updateLessonDto.LessonName;
            lesson.Class = updateLessonDto.Class;
            lesson.TeacherFirstName =
                updateLessonDto.TeacherFirstName;
            lesson.TeacherLastName =
                updateLessonDto.TeacherLastName;

            _lessonService.TUpdate(lesson);
            return Ok("Dərs məlumatları müvəffəqiyyətlə sistemdə yeniləndi.");
        }

        [HttpGet("GetLesson")]
        public IActionResult GetLesson(string lessonCode)
        {
            var lesson = _lessonService.TGetById(lessonCode);
            if (lesson == null)
            {
                return NotFound("Bu koda sahib dərs tapılmadı.");
            }
            var dtoLesson = _mapper.Map<UpdateLessonDto>(lesson);
            return Ok(dtoLesson);
        }
    }
}
