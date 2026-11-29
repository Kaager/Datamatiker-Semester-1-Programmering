using System;
using System.Collections.Generic;
using System.Text;
using Pr30_WPFCommandBinding.Models;

namespace Pr30_WPFCommandBinding.ViewModels
{
    public class ProductViewModel
    {
        public Product TheProduct { get; }
        public string Name { get; set; }
        public double Price { get; set; }

        public ProductViewModel(Product p)
        {
            TheProduct = p;
            Name = p.Name;
            Price = p.Price;
        }
    }
}
