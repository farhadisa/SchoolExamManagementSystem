using SchoolExam.BusinessLayer.Abstract;
using SchoolExam.DataAccessLayer.Abstract;
using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.BusinessLayer.Concrete
{
    public class StudentManager : IStudentService
    {
        private readonly IStudentDal _studentDal;

        public StudentManager(IStudentDal studentDal)
        {
            _studentDal = studentDal;
        }

        public void TAdd(Student entity)
        {
            _studentDal.Add(entity);
        }

        public void TDelete(Student entity)
        {
            _studentDal.Delete(entity);
        }

        public Student TGetById(params object[] keyValues)
        {
            return _studentDal.GetById(keyValues);
        }

        public List<Student> TGetListAll()
        {
            return _studentDal.GetListAll();
        }

        public void TUpdate(Student entity)
        {
            _studentDal.Update(entity);
        }
    }
}
