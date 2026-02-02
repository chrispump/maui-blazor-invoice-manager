using De.HsFlensburg.InvoiceManager.Models;
using De.HsFlensburg.InvoiceManager.ViewModels.Core;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Wrapper
{

    /// <summary>
    /// ViewModel for <see cref="Customer"/>.
    /// </summary>
    public class CustomerViewModel : ViewModelBase<Customer>
    {

        public int Id
        {
            get => Model.Id;
            set => Model.Id = value;
        }

        public AddressViewModel BillingAddress
        {
            get => (AddressViewModel)Model.BillingAddress;
            set => Model.BillingAddress = (Address)value;
        }

        public AddressViewModel ShippingAddress
        {
            get => (AddressViewModel)Model.ShippingAddress;
            set => Model.ShippingAddress = (Address)value;
        }

        public string Iban
        {
            get => Model.Iban;
            set => Model.Iban = value;
        }

        public string Bic
        {
            get => Model.Bic;
            set => Model.Bic = value;
        }

        public string Bank
        {
            get => Model.Bank;
            set => Model.Bank = value;
        }

        public InvoiceCollectionViewModel Invoices;

        public CustomerViewModel() : base()
        {
            BillingAddress = new AddressViewModel();
            ShippingAddress = new AddressViewModel();
        }

        public CustomerViewModel(CustomerViewModel viewModel) : base()
        {
            Id = viewModel.Id;
            BillingAddress = viewModel.BillingAddress;
            ShippingAddress = viewModel.ShippingAddress;
            Iban = viewModel.Iban;
            Bic = viewModel.Bic;
            Bank = viewModel.Bank;
        }

        public override void NewModelAssigned()
        {
            if (Model != null)
            {
                Invoices = new InvoiceCollectionViewModel(Model.Invoices);
            }
        }

        /// <summary>
        /// Create a new instance of the same customer.
        /// This is needed by invoices to get a new object reference,
        /// so there is no reference to the user in the CustomerCollection that can be
        /// changed anytime.
        /// </summary>
        /// <returns>Kopie des Kunden.</returns>
        public virtual CustomerViewModel ShallowCopy() => (CustomerViewModel)MemberwiseClone();

    }

}
