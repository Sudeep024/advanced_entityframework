using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework
{
    internal class Addproducts : IAddproducts
    {
        private readonly AppDbContextFactory _context;
        public Addproducts(AppDbContextFactory AddDbContext)
        {
            _context = AddDbContext;
        }
        public void addprouct()
        {
            Console.WriteLine("enter product");
            string productname=Console.ReadLine();
            Console.WriteLine("enter price of producr");
            decimal price=Convert.ToDecimal(Console.ReadLine());

            var product = new Product()
            {
                Name = productname,
                Price = price

            };
            _context.Add(product);
            _context.SaveChanges();
        }
    }
    
}
