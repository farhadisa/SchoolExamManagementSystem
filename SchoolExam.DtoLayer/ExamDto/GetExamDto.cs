using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.DtoLayer.ExamDto
{
    public class GetExamDto
    {
        public string LessonCode { get; set; }
        public int StudentId { get; set; }
        public DateTime ExamDate { get; set; }
        public byte Score { get; set; }

    }
}
