using De.HsFlensburg.InvoiceManager.Models;
using De.HsFlensburg.InvoiceManager.ViewModels.Core;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Wrapper
{
    /// <summary>
    /// ViewModel for <see cref="Invoice"/>
    /// </summary>
    public class InvoiceViewModel : ViewModelBase<Invoice>
    {

        public string UserName
        {
            get => Model.UserName;
            set => Model.UserName = value;
        }

        public AddressViewModel UserAddress
        {
            get => (AddressViewModel)Model.UserAddress;
            set => Model.UserAddress = (Address)value;
        }

        public CustomerViewModel Customer
        {
            get
            {
                if (Model.Customer is Organization)
                {
                    return (OrganizationViewModel)Model.Customer;
                }
                else
                {
                    return (PersonViewModel)Model.Customer;
                }
            }
            set
            {
                Model.Customer = value.Model;
            }
        }

        public int Id
        {
            get => Model.Id;
            set => Model.Id = value;
        }

        public DateTime BillingDate
        {
            get => Model.BillingDate;
            set => Model.BillingDate = value;
        }

        public DateTime ShippingDate
        {
            get => Model.ShippingDate;
            set => Model.ShippingDate = value;
        }

        public string Currency
        {
            get => Model.Currency;
            set => Model.Currency = value;
        }

        public string HeadText
        {
            get => Model.HeadText;
            set => Model.HeadText = value;
        }

        public string FootText
        {
            get => Model.FootText;
            set => Model.FootText = value;
        }

        public InvoicePositionCollectionViewModel Positions;

        public override void NewModelAssigned()
        {
            if (Model != null)
            {
                Positions = new InvoicePositionCollectionViewModel(this);
            }
        }

        public InvoiceViewModel()
        {
            Customer = new CustomerViewModel();
        }

        /// <summary>
        /// Get the net value of the invoice
        /// </summary>
        /// <returns>
        /// Nettobetrag
        /// </returns>
        public double GetTotalNet() => Positions.Sum(x => x.Price * x.Quantity);

        /// <summary>
        /// Get the gross value of the invoice
        /// </summary>   
        public double GetTotalGross()
        {
            var total = GetTotalNet();

            foreach (var tax in Positions.GroupByTax())
            {
                total += tax.Value.Sum(x => x.GetTotalNet() * x.Tax / 100);
            }

            return total;
        }

    }
}
