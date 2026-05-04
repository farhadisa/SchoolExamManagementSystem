namespace SchoolExam.EntityLayer.Entities
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public byte Class { get; set; }

        public List<Exam> Exams { get; set; } = new();
    }
}
