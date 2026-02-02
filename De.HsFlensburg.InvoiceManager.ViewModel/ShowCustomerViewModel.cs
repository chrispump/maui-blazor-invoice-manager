using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using De.HsFlensburg.InvoiceManager.ViewModels.Wrapper;

namespace De.HsFlensburg.InvoiceManager.ViewModels
{
    public partial class ShowCustomerViewModel : ObservableObject 
    {
        [ObservableProperty]
        private CustomerCollectionViewModel customers;

        [ObservableProperty]
        private CustomerViewModel customer;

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

        public ShowCustomerViewModel(AppViewModel app) {
            Customers = app.Customers;
        }

        /*
         * No direct editing of a customer, so we populate the view with a 
         * customer for the given id.
         */
        [RelayCommand]
        public void PopulateCustomerById(int id)
        {
            Customer = Customers.First(x => x.Id == id);

            BillingAddress = Customer.BillingAddress;
            ShippingAddress = Customer.ShippingAddress;
            Bank = Customer.Bank;
            Iban = Customer.Iban;
            Bic = Customer.Bic;

            if (Customer is OrganizationViewModel)
            {
                var organisation = new OrganizationViewModel(Customer);
                Name = organisation.Name;
                TaxId = organisation.TaxId;
            }
            else
            {
                var person = new PersonViewModel(Customer);
                Form = person.Form;
                Title = person.Title;
                Firstname = person.Firstname; 
                Lastname = person.Lastname;
            }

        }

        [RelayCommand]
        private void UpdateCustomer()
        {
            // Get the current customer an remove it
            Customer = Customers.First(x => x.Id == Customer.Id);
            Customers.Remove(Customer);
            
            if (Customer is OrganizationViewModel)
            {
                Customer = new OrganizationViewModel(Customer);
                (Customer as OrganizationViewModel).Name = Name;
                (Customer as OrganizationViewModel).TaxId = TaxId;
            }
            else
            {
                Customer = new PersonViewModel(Customer);
                (Customer as PersonViewModel).Form = Form;
                (Customer as PersonViewModel).Title = Title;
                (Customer as PersonViewModel).Firstname = Firstname;
                (Customer as PersonViewModel).Lastname = Lastname;
            }

            Customer.BillingAddress = BillingAddress;
            Customer.ShippingAddress = ShippingAddress;
            Customer.Bank = Bank;
            Customer.Iban = Iban;
            Customer.Bic = Bic;

            Customers.Add(Customer);

        }

        [RelayCommand]
        private void DeleteCustomer()
        {
            var customer = Customers.First(x => x.Id == Customer.Id);
            Customers.Remove(customer);
        }
    }
}
