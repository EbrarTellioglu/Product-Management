using Project5Buisness;
using Project5DataAccess;
using Project5Entities;

namespace Project5ConsoleUI
{
    public class Program
    {
        static void Main(string[] args)
        {
            ProductManager productManager = new ProductManager(new ProductDal());

            Console.WriteLine(productManager.GetById(79).ProductName);

            //productManager.Add(new Product {ProductName="Hardaliye", CategoryId=5, QuantityPerUnit="İçecek", UnitsInStock=6, UnitPrice=190 });
            //productManager.Update(new Product{ ProductId = 79, ProductName = "Hardaliye", CategoryId = 1, QuantityPerUnit = "En iyi İçecek", UnitsInStock = 81, UnitPrice = 190} );
            //productManager.Add(new Product { ProductName = "Kasımpatı", CategoryId = 5, QuantityPerUnit = "Çiçek", UnitsInStock = 6, UnitPrice = 460 });
            //productManager.Remove(new Product { ProductId = 80, ProductName = "Kasımpatı", CategoryId = 5, QuantityPerUnit = "Çiçek", UnitsInStock = 6, UnitPrice = 460 });

            foreach(var product in productManager.GetAll())
            {
                Console.WriteLine(product.ProductName);
            }
        }
    }
}
