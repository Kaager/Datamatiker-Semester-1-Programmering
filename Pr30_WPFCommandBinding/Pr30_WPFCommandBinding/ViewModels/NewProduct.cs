using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Pr30_WPFCommandBinding.Models;

namespace Pr30_WPFCommandBinding.ViewModels
{
    public class NewProduct : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            string name = "New Product";
            double price = 0.0;

            if (parameter is MainViewModel mvm)
            {
                mvm.AddDefaultProduct();
            }

        }
    }
}
