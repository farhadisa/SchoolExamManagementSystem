namespace SchoolExam.EntityLayer.Entities
{
    public class Lesson
    {
        public string LessonCode { get; set; }
        public string LessonName { get; set; }
        public byte Class { get; set; }
        public string TeacherFirstName { get; set; }
        public string TeacherLastName { get; set; }

        public List<Exam> Exams { get; set; } = new();
    }
}
