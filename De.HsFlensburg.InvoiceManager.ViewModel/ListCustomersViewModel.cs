using CommunityToolkit.Mvvm.ComponentModel;
using De.HsFlensburg.InvoiceManager.ViewModels.Wrapper;


namespace De.HsFlensburg.InvoiceManager.ViewModels
{
    public partial class ListCustomersViewModel : ObservableObject
    {
        [ObservableProperty]
        private CustomerCollectionViewModel customers;

        public ListCustomersViewModel(AppViewModel app) {
            Customers = app.Customers;
            Customers.CollectionChanged += CollectionChanged;
        }

        private void CollectionChanged(
            object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {;
            OnPropertyChanged(nameof(Customers));  
        }
    }
}