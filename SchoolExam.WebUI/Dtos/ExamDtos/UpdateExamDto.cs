using System.ComponentModel.DataAnnotations;

namespace SchoolExam.WebUI.Dtos.ExamDtos
{
    public class UpdateExamDto
    {
        public string LessonCode { get; set; }
        public int StudentId { get; set; }
        public DateTime ExamDate { get; set; }

        [Required(ErrorMessage = "Qiymət boş ola bilməz.")]
        [Range(0, 9, ErrorMessage = "Qiymət 0-9 arasında olmalıdır.")]
        public byte Score { get; set; }
    }
}