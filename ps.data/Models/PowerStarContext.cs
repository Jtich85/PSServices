using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ps.data.Models
{
    /// <summary>
    /// Class context
    /// This class represents the structure of database
    /// </summary>
    public class PowerStarContext : DbContext
    {
        public PowerStarContext(DbContextOptions<PowerStarContext> options) : base(options) { }

        public virtual DbSet<Customer> Customers { get; set; }

        public virtual DbSet<Product> Products { get; set; }
    }
}
