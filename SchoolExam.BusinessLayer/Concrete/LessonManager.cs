using SchoolExam.BusinessLayer.Abstract;
using SchoolExam.DataAccessLayer.Abstract;
using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.BusinessLayer.Concrete
{
    public class LessonManager : ILessonService
    {
        private readonly ILessonDal _lessonDal;

        public LessonManager(ILessonDal lessonDal)
        {
            _lessonDal = lessonDal;
        }

        public void TAdd(Lesson entity)
        {
            _lessonDal.Add(entity);
        }

        public void TDelete(Lesson entity)
        {
            _lessonDal.Delete(entity);
        }

        public Lesson TGetById(params object[] keyValues)
        {
            return _lessonDal.GetById(keyValues);
        }

        public List<Lesson> TGetListAll()
        {
            return _lessonDal.GetListAll();
        }

        public void TUpdate(Lesson entity)
        {
            _lessonDal.Update(entity);
        }
    }
}
