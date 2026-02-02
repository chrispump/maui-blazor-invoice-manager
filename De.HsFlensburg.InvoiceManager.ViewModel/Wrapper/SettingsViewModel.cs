using De.HsFlensburg.InvoiceManager.Models;
using De.HsFlensburg.InvoiceManager.ViewModels.Core;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Wrapper
{
    public class SettingsViewModel : ViewModelBase<Settings>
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

        public string Currency
        {
            get => Model.Currency;
            set => Model.Currency = value;
        }

        public bool DarkMode
        {
            get => Model.DarkMode;
            set
            {
                // Notify when darkmode changes for live update
                OnPropertyChanged(nameof(DarkMode));
                Model.DarkMode = value;
            }
        }

       
        public string DataPath {
            get => Model.DataPath;
            set => Model.DataPath = value;
        }

        public SettingsViewModel()
        {
            // Default values when the app is blank
            UserName = "John Doe";
            UserAddress = new()
            {
                Street = "123 Maple Street",
                Postcode = "12345",
                City = "Anytown"
            };

            Currency = "EUR";
            DataPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\invomanData.bin";
        }

        public override void NewModelAssigned() { }
    }
}
