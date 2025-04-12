using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ps.data.IRepository
{
    public interface IBaseRepository<E>
    {
        E Add(E entity);
        //void AddRange(List<E> entities);
        void Delete(int id);
        IQueryable<E> GetAll();
        E GetById(int id);
        E Update(E entity);
        //void UpdateRange(List<E> entities);
    }
}
