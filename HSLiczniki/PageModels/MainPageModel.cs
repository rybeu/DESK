using HSLiczniki.Models;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace HSLiczniki.PageModels
{
    public class MainPageModel : INotifyPropertyChanged
    {
        private string newCounterName = string.Empty;

        public ObservableCollection<CounterModel> Counters { get; } = new ObservableCollection<CounterModel>();

        public MainPageModel()
        {
            AddCounterCommand = new Command(AddCounter, () => !string.IsNullOrWhiteSpace(NewCounterName));
        }

        public string NewCounterName
        {
            get => newCounterName;
            set
            {
                if (newCounterName != value)
                {
                    newCounterName = value;
                    OnPropertyChanged();
                    ((Command)AddCounterCommand).ChangeCanExecute();
                }
            }
        }

        public ICommand AddCounterCommand { get; }

        private void AddCounter()
        {
            if (string.IsNullOrWhiteSpace(NewCounterName))
                return;

            Counters.Add(new CounterModel(NewCounterName.Trim()));
            NewCounterName = string.Empty;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
