using De.HsFlensburg.InvoiceManager.Models;
using De.HsFlensburg.InvoiceManager.ViewModels.Core;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Wrapper
{
    /// <summary>
    /// ViewModel for <see cref="App"/>.
    /// </summary>
    public class AppViewModel : ViewModelBase<App>
    {
        public CustomerCollectionViewModel Customers;
        public InvoiceCollectionViewModel Invoices;
        public SettingsViewModel Settings;

        public AppViewModel()
        {
            Customers = new();
            Invoices = new();
            Settings = new();

            Model.Customers = Customers.Model;
            Model.Invoices = Invoices.Model;
            Model.Settings = Settings.Model;

            Settings.PropertyChanged += SettingsPropertyChanged;
        }


        /// <summary>
        /// Triggers on <see cref="App"/> changes.
        /// Links the model <see cref="App"/> with its viewmodel.
        /// </summary>
        public override void NewModelAssigned()
        {
            if (Customers != null)
                Customers.Model = Model.Customers;

            if (Invoices != null)
                Invoices.Model = Model.Invoices;

            if (Settings != null)
                Settings.Model = Model.Settings;

            OnPropertyChanged(nameof(Customers));
            OnPropertyChanged(nameof(Invoices));
            OnPropertyChanged(nameof(Settings));
        }

        private void SettingsPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            OnPropertyChanged(nameof(Settings));
            Model.Settings = Settings.Model;
        }

    }
}
