using SchoolExam.DataAccessLayer.Abstract;
using SchoolExam.DataAccessLayer.Concrete;
using SchoolExam.DataAccessLayer.Repositories;
using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.DataAccessLayer.EntityFramework
{
    public class EfLessonDal : GenericRepository<Lesson>, ILessonDal
    {
        public EfLessonDal(SchoolExamContext context) : base(context)
        {
        }
    }
}
