using Project5Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project5DataAccess
{
    public class ProductDal : IProductDal
    {
        public void Add(Product entity)
        {
            using (Context context = new Context())
            {
                context.Products.Add(entity);
                context.SaveChanges();
            }
        }

        public List<Product> GetAll()
        {
            using (Context context = new Context())
            {
                return context.Products.ToList();
            }
        }

        public Product GetById(int id)
        {
            using (Context context = new Context())
            {
                return context.Products.SingleOrDefault(p => p.ProductId == id);
            }
        }

        public void Remove(Product entity)
        {
            using (Context context = new Context())
            {
                context.Products.Remove(context.Products.SingleOrDefault(p=>p.ProductId==entity.ProductId));
                context.SaveChanges();
            }
        }

        public void Update(Product entity)
        {
            using (Context context = new Context())
            {
                var productUpdate = context.Products.SingleOrDefault(p=>p.ProductId==entity.ProductId);
                productUpdate.ProductName = entity.ProductName;
                productUpdate.CategoryId = entity.CategoryId;
                productUpdate.QuantityPerUnit = entity.QuantityPerUnit;
                productUpdate.UnitsInStock = entity.UnitsInStock;
                productUpdate.UnitPrice = entity.UnitPrice;
                
                context.SaveChanges();
            }
        }
    }
}
