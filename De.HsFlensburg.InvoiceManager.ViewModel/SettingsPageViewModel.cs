using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using De.HsFlensburg.InvoiceManager.ViewModels.Wrapper;
using System.ComponentModel;

namespace De.HsFlensburg.InvoiceManager.ViewModels
{
    public partial class SettingsPageViewModel : ObservableObject 
    {

        [ObservableProperty]
        private AppViewModel app;

        [ObservableProperty]
        private string userName;

        [ObservableProperty]
        private AddressViewModel userAddress;

        [ObservableProperty]
        private string currency;

        [ObservableProperty]
        private string dataPath;

        [ObservableProperty]
        private bool darkMode;


        public SettingsPageViewModel(AppViewModel app)
        {
            App = app;
            App.PropertyChanged += AppPropertyChanged;
            PropertyChanged += ViewModelPropertyChanged;
    
            InitializeViewModelValues();
            OnPropertyChanged(nameof(App.Settings));
        }

        [RelayCommand]
        public void SaveSettings()
        {
            App.Settings.UserName = UserName;
            App.Settings.UserAddress = UserAddress;
            App.Settings.Currency = Currency;
            App.Settings.DataPath = DataPath;
            App.Settings.DarkMode = DarkMode;
        }

        private void InitializeViewModelValues()
        {
            UserName = App.Settings.UserName;
            UserAddress = App.Settings.UserAddress;
            Currency = App.Settings.Currency;
            DataPath = App.Settings.DataPath;
            DarkMode = App.Settings.DarkMode;
        }

        private void AppPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            InitializeViewModelValues();
        }

        private void ViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(DarkMode))
            {
                App.Settings.DarkMode = DarkMode;
                InitializeViewModelValues();
            }
        }

    }
}
