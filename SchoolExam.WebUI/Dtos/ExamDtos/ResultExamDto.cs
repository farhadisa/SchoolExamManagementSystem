namespace SchoolExam.WebUI.Dtos.ExamDtos
{
    public class ResultExamDto
    {
        public string LessonCode { get; set; }
        public int StudentId { get; set; }
        public string StudentFullName { get; set; }
        public DateTime ExamDate { get; set; }
        public byte Score { get; set; }

    }
}