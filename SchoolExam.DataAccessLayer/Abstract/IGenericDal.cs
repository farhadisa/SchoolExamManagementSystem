using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.DataAccessLayer.Abstract
{
    public interface IGenericDal<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        T GetById(params object[] keyValues);
        List<T> GetListAll();
    }
}
