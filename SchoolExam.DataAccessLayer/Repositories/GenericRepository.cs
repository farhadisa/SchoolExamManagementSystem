using SchoolExam.DataAccessLayer.Abstract;
using SchoolExam.DataAccessLayer.Concrete;
using System.ComponentModel.DataAnnotations;

namespace SchoolExam.DataAccessLayer.Repositories
{
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {

        private readonly SchoolExamContext _context;

        public GenericRepository(SchoolExamContext context)
        {
            _context = context;
        }

        public void Add(T entity)
        {
            _context.Add(entity);
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
            _context.Remove(entity);
            _context.SaveChanges();
        }

        // Exam -> composite key
        public T GetById(params object[] keyValues)
        {
            return _context.Set<T>().Find(keyValues);
        }

        public List<T> GetListAll()
        {
            return _context.Set<T>().ToList();
        }

        public void Update(T entity)
        {
            _context.Update(entity);
            _context.SaveChanges();
        }
    }
}
