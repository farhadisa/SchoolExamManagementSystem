using System.ComponentModel.DataAnnotations;

namespace SchoolExam.DtoLayer.StudentDto
{
    public class CreateStudentDto
    {
        [Required(ErrorMessage = "Ad boş ola bilməz.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soyad boş ola bilməz.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Sinif boş ola bilməz.")]
        [Range(1, 11, ErrorMessage = "Sinif 1 ilə 11 arasında olmalıdır.")]
        public byte Class { get; set; }
    }
}