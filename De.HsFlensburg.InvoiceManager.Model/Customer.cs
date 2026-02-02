using De.HsFlensburg.InvoiceManager.Models.Core;

namespace De.HsFlensburg.InvoiceManager.Models
{
    /// <summary>
    /// Model of a Customer
    /// <c>Customer</c> is polymorph and can be an instance of
    /// <see cref="Person"/> or <see cref="Organization"/> .
    /// </summary>
    [Serializable]
    public class Customer : ICollectable
    {
        private int id;
        private Address billingAddress;
        private Address shippingAddress;
        private string? iban;
        private string? bic;
        private string? bank;
        private InvoiceCollection invoices;

        /// <summary>
        /// Customer implements <see cref="ICollectable"/>.
        /// ID of the Customer.
        /// </summary>
        public int Id
        {
            get => id;
            set => id = value;
        }

        /// <summary>
        /// BillingAddress is an instance of <see cref="Address"/>
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// BillingAddress is <value>NULL</value>
        /// </exception>
        public Address BillingAddress
        {
            get => billingAddress;
            set => billingAddress = value ?? throw new ArgumentNullException(nameof(BillingAddress));
        }

        /// <summary>
        /// ShippingAddress is an instance of <see cref="Address"/>
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// ShippingAddress ist <value>NULL</value>
        /// </exception>
        public Address ShippingAddress
        {
            get => shippingAddress;
            set => shippingAddress = value ?? throw new ArgumentNullException(nameof(ShippingAddress));
        }

        /// <summary>
        /// The IBAN of the Customer
        /// </summary>
        public string Iban
        {
            get => iban ?? string.Empty;
            set => iban = value;
        }

        /// <summary>
        /// The BIC of the Customer
        /// </summary>
        public string Bic
        {
            get => bic ?? string.Empty;
            set => bic = value;
        }

        /// <summary>
        /// The Bank of the Customer
        /// </summary>
        public string Bank
        {
            get => bank ?? string.Empty;
            set => bank = value;
        }

        /// <summary>
        /// Instance of <see cref="InvoiceCollection"/>.
        /// All invoices for this Customer.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Invoices ist <value>NULL</value>
        /// </exception>
        public InvoiceCollection Invoices
        {
            get => invoices;
            set => invoices = value ?? throw new ArgumentNullException(nameof(Invoices));
        }

        /// <summary>
        /// Initializes a new instance of <see cref="Customer"/>.
        /// </summary>
        public Customer()
        {
            BillingAddress = new Address();
            ShippingAddress = new Address();
            Invoices = new InvoiceCollection();
        }

        /// <summary>
        /// Initialize with another Customer instance.
        /// Useful für type casting.
        /// </summary>
        /// <param name="customer">Kunde</param>
        public Customer(Customer customer)
        {
            Id = customer.Id;
            BillingAddress = customer.BillingAddress;
            ShippingAddress = customer.ShippingAddress;
            Iban = customer.Iban;
            Bic = customer.Bic;
            Bank = customer.Bank;
            Invoices = customer.Invoices;
        }

    }
}