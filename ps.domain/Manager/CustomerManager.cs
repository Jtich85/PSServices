using ps.data.IRepository;
using ps.data.Models;
using ps.data.Repository;
using ps.data.ViewModels;
using ps.domain.Filters;
using ps.domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ps.domain.Manager
{
    public class CustomerManager
    {
        public readonly CustomerRepository _repository;

        public CustomerManager(PowerStarContext context)
        {
            _repository = new CustomerRepository(context);
        }

        public virtual CustomerViewModel Add(CustomerViewModel viewModel)
        {
            Customer entity = this.AddConverter(viewModel);

            _repository.Add(entity);

            return viewModel;
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }

        public virtual List<CustomerViewModel> GetAll(string name)
        {
            List<Customer> source = _repository.GetAll(name);

            return CollectionConverter(source);
        }

        public CustomerViewModel GetById(int id)
        {
            Customer entity = _repository.GetById(id);

            return this.SingleConverter(entity);
        }

        public void Update(int id, CustomerViewModel viewModel)
        {
            Customer entity = _repository.GetById(id);

            if (entity == null)
            {
                throw new Exception("No se encontró el registro.");
            }

            entity = this.UpdatedConverter(viewModel, entity);

            _repository.Update(entity);
        }

        public Customer AddConverter(CustomerViewModel viewModel)
        {
            return new Customer()
            {
                Name = viewModel.Name,
                Age = viewModel.Age,
                Address = viewModel.Address
            };
        }

        public Customer UpdatedConverter(CustomerViewModel viewModel, Customer entity)
        {
            entity.Name = viewModel.Name;
            entity.Age = viewModel.Age;
            entity.Address = viewModel.Address;

            return entity;
        }

        public CustomerViewModel SingleConverter(Customer entity)
        {
            return new CustomerViewModel()
            {
                Id = entity.Id,
                Name = entity.Name,
                Age = entity.Age,
                Address = entity.Address,
                Active = entity.Active
            };
        }

        public List<CustomerViewModel> CollectionConverter(List<Customer> entities)
        {
            return entities.Select(p => new CustomerViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Age = p.Age,
                Address = p.Address,
                Active = p.Active
            }).ToList();
        }
    }
}