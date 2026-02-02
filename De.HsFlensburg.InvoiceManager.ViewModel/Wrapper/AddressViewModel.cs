using De.HsFlensburg.InvoiceManager.Models;
using De.HsFlensburg.InvoiceManager.ViewModels.Core;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Wrapper
{
    /// <summary>
    /// ViewModel for <seealso cref="Address"/>.
    /// </summary>
    public class AddressViewModel : ViewModelBase<Address>
    {
        public string Street
        {
            get => Model.Street;
            set => Model.Street = value;
        }

        public string Postcode
        {
            get => Model.Postcode;
            set => Model.Postcode = value;
        }

        public string City
        {
            get => Model.City;
            set => Model.City = value;
        }

        public AddressViewModel() { }

        public override void NewModelAssigned() { }

        /// <summary>
        /// Converts <see cref="Address"/> explicit to <see cref="AddressViewModel"/>.
        /// </summary>
        /// <param name="model">Model<param>
        public static explicit operator AddressViewModel(Address model)
        {
            return new AddressViewModel()
            {
                Street = model.Street,
                Postcode = model.Postcode,
                City = model.City,
            };
        }

        /// <summary>
        /// Converts <see cref="AddressViewModel"/> explicit to <see cref="Address"/> to.
        /// </summary>
        /// <param name="viewModel">ViewModel</param>
        public static explicit operator Address(AddressViewModel viewModel)
        {
            return new Address()
            {
                Street = viewModel.Street,
                Postcode = viewModel.Postcode,
                City = viewModel.City,
            };
        }

    }
}
