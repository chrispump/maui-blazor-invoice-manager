using System.Runtime.Serialization;

namespace De.HsFlensburg.InvoiceManager.Models
{
    /// <summary>
    /// Model of the apps settings
    /// </summary>
    [Serializable]
    public class Settings
    {
        private string userName;
        private Address userAddress;
        private string currency;
        private bool darkMode;
        private string dataPath;
        /// <summary>
        /// The user of this app, who's making the bills.
        /// Applies to all new invoices.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// UserName is <value>NULL</value>
        /// </exception>
        public string UserName
        {
            get => userName;
            set => userName = value ?? throw new ArgumentNullException(nameof(UserName));
        }

        /// <summary>
        /// UserAddress is the address of the app user.
        /// Applies to all new invoices.
        /// </summary>
         /// <exception cref="ArgumentNullException">
        /// UserAddress is <value>NULL</value>
        /// </exception>
        public Address UserAddress
        {
            get => userAddress;
            set => userAddress = value ?? throw new ArgumentNullException(nameof(UserAddress));
        }

        /// <summary>
        /// Currency for all new invoices.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Currency ist <value>NULL</value>
        /// </exception>
        public string Currency
        {
            get => currency;
            set => currency = value ?? throw new ArgumentNullException(nameof(Currency));
        }

        /// <summary>
        /// DarkMode for this application
        /// </summary>
        public bool DarkMode
        {
            get => darkMode;
            set => darkMode = value;
        }

        /// <summary>
        /// DataPath is the path where serialized data is stored in
        /// </summary>
        [IgnoreDataMember]
        public string DataPath
        {
            get => dataPath;
            set => dataPath = value;
        }

        /// <summary>
        /// Initializes an instance of <see cref="Settings"/>
        /// </summary>
        public Settings() { }
    }
}
