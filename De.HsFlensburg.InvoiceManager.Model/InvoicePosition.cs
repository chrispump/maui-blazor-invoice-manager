using De.HsFlensburg.InvoiceManager.Models.Core;

namespace De.HsFlensburg.InvoiceManager.Models
{
    /// <summary>
    /// Model of an invoice position
    /// </summary>
    [Serializable]
    public class InvoicePosition : ICollectable
    {
        private int id;
        private string text;
        private int quantity;
        private string unit;
        private int tax;
        private double price;

        /// <summary>
        /// InvoicePosition implements ICollectable.
        /// ID of the item.
        /// </summary>
        public int Id
        {
            get => id;
            set => id = value;
        }

        /// <summary>
        /// Text is the description of the item.
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Text is <value>NULL</value>
        /// </exception>
        public string Text
        {
            get => text;
            set => text = value ?? throw new ArgumentNullException(nameof(Text));
        }

        /// <summary>
        /// Quantity of the item.
        /// </summary>
        public int Quantity
        {
            get => quantity;
            set => quantity = value;
        }

        /// <summary>
        /// Unit the quantity applies for. 
        /// </summary>
        /// <exception cref="ArgumentNullException">
        /// Unit is <value>NULL</value>
        /// </exception>
        public string Unit
        {
            get => unit;
            set => unit = value ?? throw new ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Tax for the item.
        /// </summary>
        public int Tax
        {
            get => tax;
            set => tax = value;
        }

        /// <summary>
        /// Net price of the item.
        /// </summary>
        public double Price
        {
            get => price;
            set => price = value;
        }

        /// <summary>
        /// Initializes a new instance of InvoicePosition
        /// </summary>
        public InvoicePosition() { }


    }
}
