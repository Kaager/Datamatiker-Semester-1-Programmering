using System;
using System.Collections.Generic;
using System.Text;

namespace Pr30_WPFCommandBinding.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ProductType { get; set; }
        public double Price { get; set; }

        public Product (int id, string name, string type, double price)
        {
            Id = id;
            Name = name;
            ProductType = type;
            Price = price;
        }
    }
}
