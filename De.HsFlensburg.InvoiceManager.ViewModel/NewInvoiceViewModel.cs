using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using De.HsFlensburg.InvoiceManager.ViewModels.Wrapper;

namespace De.HsFlensburg.InvoiceManager.ViewModels
{
    public partial class NewInvoiceViewModel : ObservableObject 
    {
        [ObservableProperty]
        private CustomerCollectionViewModel customers;

        [ObservableProperty]
        private InvoiceCollectionViewModel invoices;

        [ObservableProperty]
        private SettingsViewModel settings;

        [ObservableProperty]
        private CustomerViewModel customer;

        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private DateTime? billingDate;

        [ObservableProperty]
        private DateTime? shippingDate;

        [ObservableProperty]
        private string currency;

        [ObservableProperty]
        private string headText;

        [ObservableProperty]
        private string footText;

        [ObservableProperty]
        private InvoicePositionViewModel position;

        [ObservableProperty]
        private InvoicePositionCollectionViewModel positions;

        public NewInvoiceViewModel(AppViewModel app)
        {
            Customers = app.Customers;
            Invoices = app.Invoices;
            Settings = app.Settings;

            // Default Values
            Id = GenerateNextInoviceId();
            BillingDate = DateTime.Today;
            ShippingDate = DateTime.Today;
            Currency = Settings.Currency;
            HeadText = "";
            FootText = "Zahlung innerhalb von 14 Tagen ab Rechnungseingang ohne Abzüge.";
            Positions = new InvoicePositionCollectionViewModel();

            ResetInvoicePosition();
        }

        [RelayCommand]
        private void AddInvoice()
        {
            CustomerViewModel newCustomer;
            if (Customer is OrganizationViewModel)
            {
                newCustomer = new OrganizationViewModel(Customer);
            }
            else
            {
                newCustomer = new PersonViewModel(Customer);
            }

            InvoiceViewModel newInvoice = new()
            {
                UserName = Settings.UserName,
                UserAddress = Settings.UserAddress,
                Customer = newCustomer,
                Id = Id,
                BillingDate = BillingDate ?? DateTime.Today,
                ShippingDate = ShippingDate ?? DateTime.Today,   
                Currency = Currency,
                HeadText = HeadText.Replace("\n", Environment.NewLine),
                FootText = FootText.Replace("\n", Environment.NewLine),
                Positions = Positions,
            };

            newInvoice.Model.Positions = Positions.Model;

            Invoices.Add(newInvoice);
            Customer.Invoices.Add(newInvoice);
        }

        [RelayCommand]
        private void AddInvoicePosition()
        {
            Position.Id = GenerateNextInovicePositionId();
            Positions.Add(Position);
            ResetInvoicePosition();
        }

        [RelayCommand]
        private void RemoveInvoicePosition(int id) {
            Positions.Remove(Positions.First(x => x.Id == id));
        }

        /// <summary>
        /// Next invoice id
        /// </summary>
        /// <returns>int</returns>
        private int GenerateNextInoviceId()
        {
            if (Invoices.Count > 0)
            {
                return Invoices.Last().Id + 1;
            }
            else 
            { 
                return 1; 
            }
        }

        /// <summary>
        /// Next id for invoice position
        /// </summary>
        /// <returns></returns>
        private int GenerateNextInovicePositionId()
        {
            if (Positions.Count > 0)
            {
                return Positions.Last().Id + 1;
            }
            else
            {
                return 1;
            }
        }

        /// <summary>
        /// Used to get a fresh position everytime a position was added
        /// </summary>
        private void ResetInvoicePosition()
        {
            Position = new()
            {
                Tax = 0,
                Unit = "Stück"
            };
        }

    }
}
