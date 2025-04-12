using ps.data.Models;
using ps.data.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ps.domain.IManager
{
    public interface IProductManager : IBaseManager<ProductViewModel, Product>
    {
    }
}
