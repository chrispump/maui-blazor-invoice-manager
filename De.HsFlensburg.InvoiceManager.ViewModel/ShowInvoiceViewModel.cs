using CommunityToolkit.Mvvm.ComponentModel;
using De.HsFlensburg.InvoiceManager.ViewModels.Wrapper;

namespace De.HsFlensburg.InvoiceManager.ViewModels
{
    public partial class ShowInvoiceViewModel : ObservableObject 
    {
        [ObservableProperty]
        private CustomerCollectionViewModel customers;

        [ObservableProperty]
        private InvoiceCollectionViewModel invoices;

        [ObservableProperty]
        private InvoiceViewModel invoice;

        public ShowInvoiceViewModel(AppViewModel app)
        {
            Customers = app.Customers;
            Invoices = app.Invoices;
        }

    }
}
