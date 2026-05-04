using Microsoft.EntityFrameworkCore;
using SchoolExam.DataAccessLayer.Abstract;
using SchoolExam.DataAccessLayer.Concrete;
using SchoolExam.DataAccessLayer.Repositories;
using SchoolExam.EntityLayer.Entities;

namespace SchoolExam.DataAccessLayer.EntityFramework
{
    public class EfExamDal : GenericRepository<Exam>, IExamDal
    {
        private readonly SchoolExamContext _context;

        public EfExamDal(SchoolExamContext context) : base(context)
        {
            _context = context;
        }

        public List<Exam> GetExamsWithStudents()
        {
            return _context.Exams
                .Include(x => x.Student)
                .ToList();
        }
    }
}