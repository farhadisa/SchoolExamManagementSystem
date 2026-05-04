using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SchoolExam.DtoLayer.StudentDto
{
    public class UpdateStudentDto
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Ad boş ola bilməz.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soyad boş ola bilməz.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Sinif boş ola bilməz.")]
        [Range(1, 11, ErrorMessage = "Sinif yalnız 1 - 11 arası ola bilər.")]
        public byte Class { get; set; }

    }
}
