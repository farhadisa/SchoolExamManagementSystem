using SchoolExam.DataAccessLayer.Abstract;
using SchoolExam.DataAccessLayer.Concrete;
using SchoolExam.DataAccessLayer.Repositories;
using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.DataAccessLayer.EntityFramework
{
    public class EfStudentDal : GenericRepository<Student>, IStudentDal
    {
        public EfStudentDal(SchoolExamContext context) : base(context)
        {
        }
    }
}
