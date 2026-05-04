using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.DtoLayer.LessonDto
{
    public class ResultLessonDto
    {
        public string LessonCode { get; set; }
        public string LessonName { get; set; }
        public byte Class { get; set; }
        public string TeacherFirstName { get; set; }
        public string TeacherLastName { get; set; }

    }
}
