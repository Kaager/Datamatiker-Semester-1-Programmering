using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using WPFAndMVVM2.Models;
using WPFAndMVVM2.ViewModels.Commands;

namespace WPFAndMVVM2.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private PersonRepository personRepo;
        public ObservableCollection<PersonViewModel> PersonsVM { get; set; }
        private PersonViewModel _selectedPersonVM;
        public PersonViewModel SelectedPersonVM 
        {
            get => _selectedPersonVM;
            set
            {
                _selectedPersonVM = value;
                OnPropertyChanged();
            }
        } 

        public MainViewModel()
        {
            personRepo = new PersonRepository();

            PersonsVM = new();
            foreach (Person person in personRepo.GetAll())
            {
                PersonsVM.Add(new PersonViewModel(person));
            }
        }

        public void AddDefaultPerson()
        {
            Person newPerson = personRepo.Add("Specify FirstName", "Specify LastName", 0, "Specify Phone");
            PersonViewModel newPersonVM = new(newPerson);
            PersonsVM.Add(newPersonVM);
            SelectedPersonVM = newPersonVM;
        }

        public void DeleteSelectedPerson()
        {
            if (SelectedPersonVM is not null)
            {
                SelectedPersonVM.DeletePerson(personRepo);
                PersonsVM.Remove(SelectedPersonVM);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        



        public ICommand DeletePersonCommand { get; } = new DeletePersonCommand();
    }
}
