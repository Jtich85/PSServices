using Microsoft.VisualBasic;
using ps.data.IRepository;
using ps.data.Models;
using ps.data.ViewModels;
using ps.domain.IManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ps.domain.Manager
{
    public class ProductManager: BaseManager<ProductViewModel, Product>, IProductManager
    {
        private readonly IProductRepository _productRepository;

        public ProductManager(IProductRepository repository) : base(repository)
        {
            _productRepository = repository;
        }

        public override Product AddConverter(ProductViewModel viewModel)
        {
            return new Product()
            {
                Name = viewModel.Name,
                Description = viewModel.Description,
                Stock = viewModel.Stock,
                Active = true
            };
        }

        public override List<ProductViewModel> CollectionConverter(List<Product> entities)
        {
            return entities.Select(e => new ProductViewModel
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                Stock = e.Stock
            }).ToList();
        }

        public override ProductViewModel SingleConverter(Product entity)
        {
            return new ProductViewModel()
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Stock = entity.Stock
            };
        }

        public override Product UpdatedConverter(ProductViewModel viewModel, Product entity)
        {
            entity.Name = viewModel.Name;
            entity.Description = viewModel.Description;
            entity.Stock = viewModel.Stock;

            return entity;
        }
    }
}
