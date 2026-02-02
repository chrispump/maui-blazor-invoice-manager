using System.Collections.ObjectModel;

namespace De.HsFlensburg.InvoiceManager.Models
{    
    /// <summary>
    /// Collection of all invoices
    /// </summary>
    [Serializable]
    public class InvoiceCollection : ObservableCollection<Invoice> { }
}
