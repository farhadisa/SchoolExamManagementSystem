using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolExam.BusinessLayer.Abstract
{
    public interface IGenericService<T> where T : class
    {
        void TAdd(T entity);
        void TUpdate(T entity);
        void TDelete(T entity);
        T TGetById(params object[] keyValues);
        List<T> TGetListAll();
    }
}
