using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace WPFAndMVVM2.ViewModels.Commands
{
    public class DeletePersonCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            if (parameter is MainViewModel mvm)
            {
                mvm.DeleteSelectedPerson();
            }
        }
    }
}
