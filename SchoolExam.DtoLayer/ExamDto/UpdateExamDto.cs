using System.ComponentModel.DataAnnotations;

namespace SchoolExam.DtoLayer.ExamDto
{
    public class UpdateExamDto
    {
        [Required(ErrorMessage = "Boş ola bilməz.")]
        public string LessonCode { get; set; }

        [Required(ErrorMessage = "Boş ola bilməz.")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Boş ola bilməz.")]
        public DateTime ExamDate { get; set; }

        [Range(0, 9, ErrorMessage = "Qiymət yalnız 0 ilə 9 arasında ola bilər.")]
        public byte Score { get; set; }
    }
}