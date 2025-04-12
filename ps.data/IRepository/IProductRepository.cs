using ps.data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ps.data.IRepository
{
    public interface IProductRepository: IBaseRepository<Product>
    {
    }
}
