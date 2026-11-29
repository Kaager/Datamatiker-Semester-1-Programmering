using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Pr30_WPFCommandBinding.ViewModels
{
    public class DeleteProduct : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter)
        {
            if (parameter is MainViewModel mvm)
            {
                if (mvm.SelectedProductVM is not null)
                    return true;
            }
            return false;
        }

        public void Execute(object? parameter)
        {
            if (parameter is MainViewModel mvm)
            {
                mvm.DeleteProduct();
            }
        }
    }
}
