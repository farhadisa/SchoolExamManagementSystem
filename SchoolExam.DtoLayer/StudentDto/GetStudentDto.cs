using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.DtoLayer.StudentDto
{
    public class GetStudentDto
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public byte Class { get; set; }

    }
}
