namespace De.HsFlensburg.InvoiceManager.Models
{
    /// <summary>
    /// Model of this Applikation
    /// </summary>
    [Serializable]
    public class App
    {
        private CustomerCollection customers;
        private InvoiceCollection invoices;
        private Settings settings;

        /// <summary>
        /// Instance of <see cref="CustomerCollection"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Customers ist <value>NULL</value>
        /// </exception>
        public CustomerCollection Customers
        {
            get => customers;
            set => customers = value ?? throw new ArgumentNullException(nameof(customers));
        }

        /// <summary>
        /// Instance of <see cref="InvoiceCollection"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Invoices ist <value>NULL</value>
        /// </exception>
        public InvoiceCollection Invoices
        {
            get => invoices;
            set => invoices = value ?? throw new ArgumentNullException(nameof(invoices));
        }

        /// <summary>
        /// Instance of von <see cref="Settings"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Settings ist <value>NULL</value>
        /// </exception>
        public Settings Settings
        {
            get => settings;
            set => settings = value ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>
        /// Initializes a new instance of <see cref="App"/>.
        /// </summary>
        public App()
        {
            customers = new CustomerCollection();
            invoices = new InvoiceCollection();
            settings = new Settings();
        }

    }
}
