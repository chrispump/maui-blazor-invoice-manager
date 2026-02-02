using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using De.HsFlensburg.InvoiceManager.ViewModels.Wrapper;

namespace De.HsFlensburg.InvoiceManager.ViewModels
{
    public partial class NewCustomerViewModel : ObservableObject 
    {

        [ObservableProperty]
        private CustomerCollectionViewModel customers;

        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private FormOfAddressViewModel form;

        [ObservableProperty]
        private string title;

        [ObservableProperty]
        private string firstname;

        [ObservableProperty]
        private string lastname;

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string taxId;

        [ObservableProperty]
        private AddressViewModel billingAddress;

        [ObservableProperty]
        private AddressViewModel shippingAddress;

        [ObservableProperty]
        private string bank;

        [ObservableProperty]
        private string iban;

        [ObservableProperty]
        private string bic;

        public NewCustomerViewModel(AppViewModel app) 
        {
            Customers = app.Customers;

            // Default values
            Id = GenerateNextCustomerId();
            BillingAddress = new();
            ShippingAddress = new();
        }

        [RelayCommand]
        private void AddCustomer(string customerType)
        {
            CustomerViewModel customer = new()
            {
                Id = Id,
                BillingAddress = BillingAddress,
                ShippingAddress = ShippingAddress,
                Iban = Iban,
                Bic = Bic,
                Bank = Bank,
            };

            if (customerType == "organization") 
            {
                Customers.Add(new OrganizationViewModel(customer)
                {
                    Name = Name,
                    TaxId = TaxId,
                });
            } 
            else 
            { 
                Customers.Add(new PersonViewModel(customer)
                {
                    Form = Form,
                    Title = Title,
                    Firstname = Firstname,
                    Lastname = Lastname,
                });                      
            }
        }

        /// <summary>
        /// Get the next customer id
        /// </summary>
        /// <returns>int</returns>
        private int GenerateNextCustomerId()
        {
           return Customers.Count > 0 ? Customers.Last().Id + 1 : 1;
        }

    }
}
