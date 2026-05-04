namespace SchoolExam.EntityLayer.Entities
{
    public class Exam
    {
        public string LessonCode { get; set; }
        public int StudentId { get; set; }
        public DateTime ExamDate { get; set; }
        public byte Score { get; set; }  // 0-9 arası qiymət
        public Lesson Lesson { get; set; }
        public Student Student { get; set; }
    }
}