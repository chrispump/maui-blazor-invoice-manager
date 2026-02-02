namespace De.HsFlensburg.InvoiceManager.Models
{
    /// <summary>
    /// Model of an simple Address.
    /// </summary>
    [Serializable]
    public class Address
    {
        private string street;
        private string postcode;
        private string city;

        /// <summary>Street and house number</summary>
        /// <exception cref="ArgumentNullException"
        /// Street is <value>NULL</value>
        /// </exception>
        public string Street
        {
            get => street;
            set => street = value ?? throw new ArgumentNullException(nameof(street));
        }

        /// <summary>The Postcode of the Address</summary>
        /// <exception cref="ArgumentNullException"
        /// Postcode is <value>NULL</value>
        /// </exception>
        public string Postcode
        {
            get => postcode;
            set => postcode = value ?? throw new ArgumentNullException(nameof(postcode));
        }

        /// <summary>The Citiy of the Address</summary>
        /// <exception cref="ArgumentNullException"
        /// City is <value>NULL</value>
        /// </exception>
        public string City
        {
            get => city;
            set => city = value ?? throw new ArgumentNullException(nameof(city));
        }

        /// <summary>
        /// Initializes a new instance of Address with default values.
        /// </summary>
        public Address() : this(string.Empty, string.Empty, string.Empty) { }

        /// <summary>
        /// Iniitializes a new instance of Address by parameters.
        /// </summary>
        /// <param name="street"></param>
        /// <param name="postcode"></param>
        /// <param name="city"></param>
        public Address(string street, string postcode, string city)
        {
            Street = street;
            Postcode = postcode;
            City = city;
        }
    }
}
