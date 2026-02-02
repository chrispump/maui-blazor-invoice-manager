using System.Collections.ObjectModel;

namespace De.HsFlensburg.InvoiceManager.Models
{
    /// <summary>
    /// Collection of all positions of an invoice
    /// <see cref="ObservableCollection{InvoicePosition}"/>
    /// </summary>
    [Serializable]
    public class InvoicePositionCollection : ObservableCollection<InvoicePosition> { }
}
