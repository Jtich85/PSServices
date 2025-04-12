using ps.data.Helpers;
using ps.data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ps.data.Repository
{
    public class CustomerRepository
    {
        public readonly PowerStarContext _context;

        public CustomerRepository(PowerStarContext context)
        {
            _context = context;
        }

        public Customer Add(Customer entity)
        {
            _context.Set<Customer>().Add(entity);
            _context.SaveChanges();

            return entity;
        }

        public void Delete(int id)
        {
            var entity = this.GetById(id);

            GenericObject.TrySetProperty(entity, "Active", false);

            _context.SaveChanges();
        }

        public List<Customer> GetAll(string name)
        {
            return _context.Set<Customer>().Where(p => p.Name.Contains(name)).ToList();
        }

        public Customer GetById(int id)
        {
            return _context.Set<Customer>().Find(id);
        }

        public Customer Update(Customer entity)
        {
            _context.Set<Customer>().Update(entity);
            _context.SaveChanges();

            return entity;
        }

        public void UpdateRange(List<Customer> entities)
        {
            _context.Set<Customer>().UpdateRange(entities);
            _context.SaveChanges();
        }
    }
}
