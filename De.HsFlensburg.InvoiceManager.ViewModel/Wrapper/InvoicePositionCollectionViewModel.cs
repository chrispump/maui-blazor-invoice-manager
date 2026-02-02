using De.HsFlensburg.InvoiceManager.Models;
using De.HsFlensburg.InvoiceManager.ViewModels.Core;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Wrapper
{
    /// <summary>
    /// ViewModel for <see cref="InvoicePosition"/>.
    /// </summary>
    public class InvoicePositionCollectionViewModel : ViewModelSyncCollection<InvoicePositionViewModel, InvoicePosition, InvoicePositionCollection>
    {
        public InvoicePositionCollectionViewModel() { }

        public InvoicePositionCollectionViewModel(InvoiceViewModel viewModel) : base(viewModel.Model.Positions) { }

        public InvoicePositionCollectionViewModel(InvoicePositionCollection invoicePositionCollection) : base(invoicePositionCollection) { }

        public override void NewModelAssigned() { }

        /// <summary>
        /// Create a new Dictionary with all taxes grouped by value.
        /// </summary>
        /// <returns>Dictionary</returns>
        public Dictionary<int, List<InvoicePositionViewModel>> GroupByTax()
        {
            Dictionary<int, List<InvoicePositionViewModel>> taxes = new();
            foreach (var position in this)
            {
                if (!taxes.TryGetValue(position.Tax, out List<InvoicePositionViewModel>? value))
                {
                    value = new();
                    taxes.Add(position.Tax, value);
                }

                value.Add(position);
            }

            return taxes;

        }
    }
}
