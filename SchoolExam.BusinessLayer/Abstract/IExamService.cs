using SchoolExam.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.BusinessLayer.Abstract
{
    public interface IExamService : IGenericService<Exam>
    {
        List<Exam> TGetExamsWithStudents();
    }
}
