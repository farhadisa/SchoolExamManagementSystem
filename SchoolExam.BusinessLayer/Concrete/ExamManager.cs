using SchoolExam.BusinessLayer.Abstract;
using SchoolExam.DataAccessLayer.Abstract;
using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.BusinessLayer.Concrete
{
    public class ExamManager : IExamService
    {
        private readonly IExamDal _examDal;

        public ExamManager(IExamDal examDal)
        {
            _examDal = examDal;
        }

        public void TAdd(Exam entity)
        {
            _examDal.Add(entity);
        }

        public void TDelete(Exam entity)
        {
            _examDal.Delete(entity);
        }

        public Exam TGetById(params object[] keyValues)
        {
            return _examDal.GetById(keyValues);
        }

        public List<Exam> TGetExamsWithStudents()
        {
            return _examDal.GetExamsWithStudents();
        }

        public List<Exam> TGetListAll()
        {
            return _examDal.GetListAll();
        }

        public void TUpdate(Exam entity)
        {
            _examDal.Update(entity);
        }
    }
}
