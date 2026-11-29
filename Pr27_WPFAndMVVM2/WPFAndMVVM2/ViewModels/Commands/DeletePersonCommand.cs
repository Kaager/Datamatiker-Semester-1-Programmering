using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace WPFAndMVVM2.ViewModels.Commands
{
    public class DeletePersonCommand : ICommand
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
                if (mvm.SelectedPersonVM is not null)
                    return true;
            }
            return false;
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
