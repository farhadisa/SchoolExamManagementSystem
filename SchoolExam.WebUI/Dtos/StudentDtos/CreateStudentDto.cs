using System.ComponentModel.DataAnnotations;

namespace SchoolExam.WebUI.Dtos.StudentDtos
{
    public class CreateStudentDto
    {
        [Required(ErrorMessage = "Xana boş ola bilməz.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Xana boş ola bilməz.")]
        public string LastName { get; set; }

        [Range(0, 11, ErrorMessage = "0-11 arasında rəqəm yazın.")]
        public byte Class { get; set; }
    }
}