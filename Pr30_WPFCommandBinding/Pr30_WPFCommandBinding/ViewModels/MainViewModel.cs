using Pr30_WPFCommandBinding.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace Pr30_WPFCommandBinding.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ProductRepo _productRepo;
        public ObservableCollection<ProductViewModel> ProductsVM { get; set; }
        private ProductViewModel _selectedProductVM;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public ProductViewModel SelectedProductVM
        {
            get => _selectedProductVM;
            set
            {
                _selectedProductVM = value;
                OnPropertyChanged();
            }
        }

        public ICommand NewProductCommand { get; } = new NewProduct();
        public ICommand DeleteProductCommand { get; } = new DeleteProduct();

        public MainViewModel()
        {
            _productRepo = new();
            ProductsVM = new();
            foreach (Product p in _productRepo.products)
            {
                ProductsVM.Add(new ProductViewModel(p));
            }
        }

        public void AddDefaultProduct()
        {
            _productRepo.AddProduct("New Product", "dunno", 0.0);
            ProductViewModel newP = new(_productRepo.products[^1]);
            ProductsVM.Add(newP);
            SelectedProductVM = newP;
        }

        public void DeleteProduct()
        {
            _productRepo.products.Remove(SelectedProductVM.TheProduct);
            ProductsVM.Remove(SelectedProductVM);
        }
    }
}
