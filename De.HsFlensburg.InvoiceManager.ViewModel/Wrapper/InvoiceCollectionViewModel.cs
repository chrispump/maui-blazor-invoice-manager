using De.HsFlensburg.InvoiceManager.Models;
using De.HsFlensburg.InvoiceManager.ViewModels.Core;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Wrapper
{
    /// <summary>
    /// ViewModel for <see cref="InvoiceCollection"/>.
    /// </summary>
    public class InvoiceCollectionViewModel : ViewModelSyncCollection<InvoiceViewModel, Invoice, InvoiceCollection>
    {
        public InvoiceCollectionViewModel() : base() { }
        public InvoiceCollectionViewModel(InvoiceCollection invoices) : base(invoices) { }
        public override void NewModelAssigned() { }

        /// <summary>
        /// Get the sum of all net values.
        /// </summary>
        public double GetTotalNet()
        {
            double sum = 0;
            foreach (var invoice in this)
            {
                sum += invoice.GetTotalNet();
            }

            return sum;
        }

        /// <summary>
        /// Get the sum of all taxes in all invocies.
        /// </summary>

        public double GetTotalTaxes()
        {
            double sum = 0;
            foreach (var invoice in this)
            {
                foreach (var position in invoice.Positions)
                {
                    sum += position.Price * position.Quantity * position.Tax / 100;
                }
            }

            return sum;
        }

        /// <summary>
        /// Get the sum of all gross values
        /// </summary>
        public double GetTotalGross()
        {
            double sum = 0;
            foreach (var invoice in this)
            {
                sum += invoice.GetTotalGross();
            }

            return sum;
        }

        /// <summary>
        /// Get the quota of customer types in all existing invoices
        /// </summary>
        /// <returns>Dictionary</returns>
        public Dictionary<string, int> GetCustomerQuota()
        {
            Dictionary<string, int> quota = new()
            {
                { "organization", 0 },
                { "person", 0 }
            };

            foreach (var invoice in this)
            {
                quota[invoice.Customer is OrganizationViewModel ? "organization" : "person"] += 1;
            }

            return quota;
        }
    }
}
