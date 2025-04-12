using ps.data.IRepository;
using ps.data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ps.data.Repository
{
    public class ProductRepository : BaseRepository<Product> , IProductRepository
    {
        public ProductRepository(PowerStarContext context) : base(context) { }
    }
}
