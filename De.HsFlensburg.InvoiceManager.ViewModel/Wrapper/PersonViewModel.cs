using De.HsFlensburg.InvoiceManager.Models;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Wrapper
{
    public partial class PersonViewModel : CustomerViewModel
    {

        public FormOfAddressViewModel Form
        {
            get
            {
                return (FormOfAddressViewModel)(Model as Person).Form;
            }
            set
            {
                (Model as Person).Form = (FormOfAddress)value;
            }
        }

        public string Title
        {
            get => (Model as Person).Title;
            set => (Model as Person).Title = value;
        }

        public string Firstname
        {
            get => (Model as Person).Firstname;
            set => (Model as Person).Firstname = value;
        }
        public string Lastname
        {
            get => (Model as Person).Lastname;
            set => (Model as Person).Lastname = value;
        }

        public PersonViewModel() : base()
        {
            Model = new Person();
        }
        public PersonViewModel(CustomerViewModel viewModel) : base(viewModel)
        {
            Model = new Person(viewModel.Model);
        }

        /// <summary>
        /// Siehe <see cref="CustomerViewModel.ShallowCopy"/>
        /// </summary>
        public override PersonViewModel ShallowCopy() => (PersonViewModel)MemberwiseClone();

        /// <summary>
        /// Explicit conversion of <see cref="Customer"/> to Person
        /// </summary>
        /// <param name="model"></param>
        public static explicit operator PersonViewModel(Customer model)
        {

            return new PersonViewModel()
            {
                Id = model.Id,
                Form = (FormOfAddressViewModel)(model as Person).Form,
                Title = (model as Person).Title,
                Firstname = (model as Person).Firstname,
                Lastname = (model as Person).Lastname,
                BillingAddress = (AddressViewModel)model.BillingAddress,
                ShippingAddress = (AddressViewModel)model.ShippingAddress,
                Bank = model.Bank,
                Iban = model.Iban,
                Bic = model.Bic,
            };

        }


    }
}
