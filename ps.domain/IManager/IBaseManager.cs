using ps.domain.Filters;
using ps.domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ps.domain.IManager
{
    public interface IBaseManager<VM, E> where VM : class where E : class
    {
        VM Add(VM state);

        void Delete(int id);

        Tuple<List<VM>, PagedResult<E>> GetAll(QueryParameter pagingParameter, IFilter filter);

        VM GetById(int id);

        void Update(int id, VM state);
    }
}
