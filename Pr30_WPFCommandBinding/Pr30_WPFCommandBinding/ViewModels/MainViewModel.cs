using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Pr30_WPFCommandBinding.Models;

namespace Pr30_WPFCommandBinding.ViewModels
{
    public class MainViewModel
    {
        private ProductRepo _productRepo = new();
        public ObservableCollection<ProductViewModel> ProductsVM = new();

    }
}
