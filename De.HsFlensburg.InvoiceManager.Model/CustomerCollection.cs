using System.Collections.ObjectModel;

namespace De.HsFlensburg.InvoiceManager.Models
{
    /// <summary>
    /// The Collection of all Customers
    /// </summary>
    [Serializable]
    public class CustomerCollection : ObservableCollection<Customer> { }
}
