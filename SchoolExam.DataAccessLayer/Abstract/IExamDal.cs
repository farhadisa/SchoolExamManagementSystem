using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.DataAccessLayer.Abstract
{
    public interface IExamDal : IGenericDal<Exam>
    {
        List<Exam> GetExamsWithStudents();
    }
}
