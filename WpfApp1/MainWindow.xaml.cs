using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using TaskManager.Models; // Если TaskItem в папке Models

namespace WpfApp1
{
    public partial class MainWindow : Window, INotifyPropertyChanged  // Исправлено: INotifyPropertyChanged, а не IPropertyChanged
    {
        private ObservableCollection<TaskItem> _tasks = new ObservableCollection<TaskItem>();  // Исправлено: _tasks, а не _newObservableCollection
        private string _newTaskText = string.Empty;

        public ObservableCollection<TaskItem> Tasks
        {
            get => _tasks;
            set
            {
                _tasks = value;
                OnPropertyChanged();
            }
        }

        public string NewTaskText
        {
            get => _newTaskText;
            set
            {
                _newTaskText = value;
                OnPropertyChanged();
                // Обновляем команду добавления
                (AddTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        // Добавьте эти свойства
        public int TotalTasksCount => Tasks.Count;
        public int CompletedTasksCount => Tasks.Count(t => t.IsCompleted);

        public ICommand AddTaskCommand { get; }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            AddTaskCommand = new RelayCommand(AddTask, CanAddTask);

            // Подписываемся на изменения коллекции для обновления статистики
            Tasks.CollectionChanged += (s, e) => UpdateStatistics();
        }

        private bool CanAddTask(object parameter)
        {
            return !string.IsNullOrWhiteSpace(NewTaskText);
        }

        private void AddTask(object parameter)
        {
            var newTask = new TaskItem
            {
                Description = NewTaskText,
                IsCompleted = false
            };

            Tasks.Add(newTask);
            NewTaskText = string.Empty;

            // Подписываемся на изменения задачи
            newTask.PropertyChanged += (s, e) => UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            OnPropertyChanged(nameof(TotalTasksCount));
            OnPropertyChanged(nameof(CompletedTasksCount));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Вспомогательный класс для команд
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        public event EventHandler CanExecuteChanged;

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}