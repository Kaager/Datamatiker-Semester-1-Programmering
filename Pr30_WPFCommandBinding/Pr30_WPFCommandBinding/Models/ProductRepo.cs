using System;
using System.Collections.Generic;
using System.Text;

namespace Pr30_WPFCommandBinding.Models
{
    public class ProductRepo
    {
        public List<Product> products { get; set; }
        private int _nextID = 1;

        public ProductRepo()
        {
            InitializeRepo();
        }

        private void InitializeRepo()
        {
            products = new();
            AddProduct("Apple", "dunno", 7.95);
            AddProduct("Orange", "dunno", 5.50);
            AddProduct("Banana", "dunno", 8.25);
        }

        public void AddProduct(string name, string type, double price)
        {
            products.Add(new Product(_nextID, name, type, price));
            _nextID++;
        }
    }
}
