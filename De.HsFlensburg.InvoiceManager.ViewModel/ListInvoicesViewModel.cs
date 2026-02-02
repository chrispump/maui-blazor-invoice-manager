using CommunityToolkit.Mvvm.ComponentModel;
using De.HsFlensburg.InvoiceManager.ViewModels.Wrapper;

namespace De.HsFlensburg.InvoiceManager.ViewModels
{
    public partial class ListInvoicesViewModel : ObservableObject
    {
        [ObservableProperty]
        private InvoiceCollectionViewModel invoices;

        [ObservableProperty]
        private SettingsViewModel settings;

        public ListInvoicesViewModel(AppViewModel app)
        {
            Invoices = app.Invoices;
            Settings = app.Settings;

            Invoices.CollectionChanged += CollectionChanged;
        }

        private void CollectionChanged(object? sender, 
            System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(Invoices));
        }


    }
}
