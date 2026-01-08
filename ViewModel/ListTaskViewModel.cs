using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using wpf_practica.Commands;

namespace wpf_practica.ViewModel
{
    public class ListTaskViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Model.Task> Tasks { get; }
            = new ObservableCollection<Model.Task>();

        private string _newTask;

        public string NewTask { 
            get => _newTask;
            set {
                if (_newTask != value)
                {
                    _newTask = value;
                    OnPropertyChanged();
                }
            } 
        }

        public Model.Task SelectedTask { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public ICommand AddTask { get; set; }

        public ICommand RemoveTask { get; set; }

        public ListTaskViewModel()
        {
            AddTask = new RelayCommand(AddTaskAction);
            RemoveTask = new RelayCommand(RemoveTaskAction);
        }

        private void AddTaskAction()
        {
            try
            {
                Tasks.Add(new Model.Task
                {
                    Description = NewTask,
                    Completed = false
                }
                );

                NewTask = string.Empty;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

        private void RemoveTaskAction()
        {
            if (SelectedTask != null)
            {
                Tasks.Remove(SelectedTask);
                SelectedTask = null;
            }
        }

        
    }
}
