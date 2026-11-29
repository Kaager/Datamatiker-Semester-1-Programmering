using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Pr30_WPFCommandBinding.Models;

namespace Pr30_WPFCommandBinding.ViewModels
{
    public class MainViewModel
    {
        private ProductRepo _productRepo;
        public ObservableCollection<ProductViewModel> ProductsVM { get; set; }
        public ProductViewModel SelectedProductVM { get; set; }

        public MainViewModel()
        {
            _productRepo = new();
            ProductsVM = new();
            foreach (Product p in _productRepo.products)
            {
                ProductsVM.Add(new ProductViewModel(p));
            }
        }
    }
}
