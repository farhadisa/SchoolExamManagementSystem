using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SchoolExam.DtoLayer.LessonDto
{
    public class UpdateLessonDto
    {
        [Required(ErrorMessage = "Dərs kodu boş ola bilməz.")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Dərs kodu yalnız 3 hərfli ola bilər.")]
        public string LessonCode { get; set; }

        [Required(ErrorMessage = "Dərs adı boş ola bilməz.")]
        public string LessonName { get; set; }

        [Required(ErrorMessage = "Sinif boş ola bilməz.")]
        [Range(1, 11, ErrorMessage = "Sinif 1 ilə 11 arasında olmalıdır.")]
        public byte Class { get; set; }

        [Required(ErrorMessage = "Müəllim adı boş ola bilməz.")]
        public string TeacherFirstName { get; set; }

        [Required(ErrorMessage = "Müəllim soyadı boş ola bilməz.")]
        public string TeacherLastName { get; set; }

    }
}
