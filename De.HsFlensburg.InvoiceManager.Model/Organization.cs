using System.ComponentModel.Design;

namespace De.HsFlensburg.InvoiceManager.Models
{
    /// <summary>
    /// Model of an Organization. Extends Customer.
    /// </summary>
    [Serializable]
    public class Organization : Customer
    {
        private string name;
        private string taxId;

        /// <summary>
        /// Name of the organization
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Name is <value>NULL</value>
        /// </exception>
        public string Name
        {
            get => name;
            set => name = value;
        }

        /// <summary>
        /// TaxId of the organization
        /// </summary>
        public string TaxId
        {
            get => taxId;
            set => taxId = value;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="Organization"/>
        /// </summary>
        public Organization() : base()  { }

        /// <summary>
        /// Initializes a new instance with an object of  <see cref="Customer"/>.
        /// Calls the constructor of the parent class with the same parameter.
        /// </summary>
        /// <param name="customer"></param>
        public Organization(Customer customer) : base(customer)
        {
            if (customer is Organization)
            {
                Name = (customer as Organization).Name;
                TaxId = (customer as Organization).TaxId;
            }
        }

    }

}
