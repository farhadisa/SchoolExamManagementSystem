using System.ComponentModel.DataAnnotations;

namespace SchoolExam.WebUI.Dtos.ExamDtos
{
    public class CreateExamDto
    {
        [Required(ErrorMessage = "Dərs kodu boş ola bilməz.")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Dərs kodu yalnız 3 hərfli ola bilər.")]
        public string LessonCode { get; set; }

        [Required(ErrorMessage = "Şagird adı boş ola bilməz.")]
        [Range(1, int.MaxValue, ErrorMessage = "Şagird ID düzgün deyil.")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Tarix düzgün deyil.")]
        public DateTime ExamDate { get; set; }

        [Required(ErrorMessage = "Qiymət boş ola bilməz.")]
        [Range(0, 9, ErrorMessage = "Qiymət 0-9 arasında olmalıdır.")]
        public byte Score { get; set; }
    }
}