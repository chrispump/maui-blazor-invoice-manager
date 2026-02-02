namespace De.HsFlensburg.InvoiceManager.Models
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class Person : Customer
    {
        private FormOfAddress form;
        private string title;
        private string firstname;
        private string lastname;

        /// <summary>
        /// See <see cref="FormOfAddress"/>
        /// </summary>
        public FormOfAddress Form
        {
            get => form;
            set => form = value;
        }

        /// <summary>
        /// The title of a person
        /// </summary>
        public string Title
        {
            get => title;
            set => title = value;
        }

        /// <summary>
        /// Firstname of a person
        /// </summary>
        public string Firstname
        {
            get => firstname;
            set => firstname = value ?? throw new ArgumentNullException(nameof(Firstname));
        }

        /// <summary>
        /// Lastname of a person
        /// </summary>
        public string Lastname
        {
            get => lastname;
            set => lastname = value ?? throw new ArgumentNullException(nameof(Lastname));
        }

        /// <summary>
        /// Initializes a new instance of <see cref="Person"/>.
        /// </summary>
        public Person() { }

        /// <summary>
        /// Initializes a new instance of <see cref="Person"/>
        /// with an object of type <see cref="Customer"/>.
        /// Calls the constructor of the parent class with the same parameter.
        /// </summary>
        /// <param name="customer"></param>
        public Person(Customer customer) : base(customer)
        {
            if (customer is Person)
            {
                Form = (customer as Person).Form;
                Title = (customer as Person).Title;
                Firstname = (customer as Person).Firstname;
                Lastname = (customer as Person).Lastname;
            }
        }

    }
}
