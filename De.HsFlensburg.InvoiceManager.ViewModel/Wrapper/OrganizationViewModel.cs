using De.HsFlensburg.InvoiceManager.Models;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Wrapper
{
    public partial class OrganizationViewModel : CustomerViewModel
    {
        public string Name
        {
            get => (Model as Organization).Name;
            set => (Model as Organization).Name = value;
        }
        public string TaxId
        {
            get => (Model as Organization).TaxId;
            set => (Model as Organization).TaxId = value;
        }

        public OrganizationViewModel() : base()
        {
            Model = new Organization();
        }

        public OrganizationViewModel(CustomerViewModel viewModel) : base(viewModel)
        {
            Model = new Organization(viewModel.Model);
        }

        /// <summary>
        /// See <see cref="CustomerViewModel.ShallowCopy"/>
        /// </summary>
        public override OrganizationViewModel ShallowCopy() => (OrganizationViewModel)MemberwiseClone();

        /// <summary>
        /// Explicit conversion of a <see cref="Customer"/> to an Organization.
        /// </summary>
        /// <param name="model"></param>
        public static explicit operator OrganizationViewModel(Customer model)
        {
            return new OrganizationViewModel()
            {
                Id = model.Id,
                Name = (model as Organization).Name,
                TaxId = (model as Organization).TaxId,
                BillingAddress = (AddressViewModel)model.BillingAddress,
                ShippingAddress = (AddressViewModel)model.ShippingAddress,
                Bank = model.Bank,
                Iban = model.Iban,
                Bic = model.Bic,
            };
        }

    }
}
