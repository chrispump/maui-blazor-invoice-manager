using De.HsFlensburg.InvoiceManager.Models.Core;

namespace De.HsFlensburg.InvoiceManager.Models
{
    /// <summary>
    /// Model of an Invoice
    /// </summary>
    [Serializable]
    public class Invoice : ICollectable
    {
        private string userName;
        private Address userAddress;
        private Customer customer;
        private int id;
        private DateTime billingDate;
        private DateTime shippingDate;
        private string currency;
        private string headText;
        private string footText;
        private InvoicePositionCollection positions;

        /// <summary>
        /// Name of the app user. Usually the person who takes the
        /// invoice into account.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// UserName ist <value>NULL</value>
        /// </exception>
        public string UserName
        {
            get => userName;
            set => userName = value ?? throw new ArgumentNullException(nameof(UserName));
        }

        /// <summary>
        /// The address of the app user.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// UserAddress ist <value>NULL</value>
        /// </exception>
        public Address UserAddress
        {
            get => userAddress;
            set => userAddress = value ?? throw new ArgumentNullException(nameof(UserAddress));
        }

        /// <summary>
        /// The Recipient of the invoice 
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Customer ist <value>NULL</value>
        /// </exception>
        public Customer Customer
        {
            get => customer;
            set => customer = value ?? throw new ArgumentNullException(nameof(Customer));
        }

        /// <summary>
        /// Invoice implements <see cref="ICollectable"/>.
        /// ID of the Invoice.
        /// </summary>
        public int Id
        {
            get => id;
            set => id = value;
        }


        /// <summary>
        /// BillingDate is an instance of DateTime.
        /// </summary>
        public DateTime BillingDate
        {
            get => billingDate;
            set => billingDate = value;
        }

        /// <summary>
        /// ShippingDate is an instance of DateTime.
        /// </summary>
        public DateTime ShippingDate
        {
            get => shippingDate;
            set => shippingDate = value;
        }

        /// <summary>
        /// The currency used for this invoice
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
        /// HeadText of the invoice.
        /// </summary>
        public string HeadText
        {
            get => headText;
            set => headText = value;
        }

        /// <summary>
        /// FootText of the invoice.
        /// </summary>
        public string FootText
        {
            get => footText;
            set => footText = value;
        }

        /// <summary>
        /// Positions is an instance of <see cref="InvoicePositionCollection"/>.
        /// All positions of an invoice.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Positions is <value>NULL</value>
        /// </exception>
        public InvoicePositionCollection Positions
        {
            get => positions;
            set => positions = value ?? throw new ArgumentNullException(nameof(Positions));
        }

        /// <summary>
        /// Initializes a new instance of <see cref="Invoice"/>
        /// with a new instance of von <seealso cref="Positions"/>
        /// </summary>
        public Invoice()
        {
            Positions = new InvoicePositionCollection();
        }

    }
}

