using De.HsFlensburg.InvoiceManager.Models;
using De.HsFlensburg.InvoiceManager.ViewModels.Core;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Wrapper
{
    /// <summary>
    /// ViewModelCollection for <see cref="CustomerCollection"/>
    /// </summary>
    public class CustomerCollectionViewModel : ViewModelSyncCollection<CustomerViewModel, Customer, CustomerCollection>
    {
        public override void NewModelAssigned()
        {
            // Map the polymorph models to their viewmodel counterparts.
            for (int i = 0; i < Count; i++)
            {
                if (this[i].Model is Person)
                {
                    this[i] = new PersonViewModel(this[i]);
                }
                else if (this[i].Model is Organization)
                {
                    this[i] = new OrganizationViewModel(this[i]);
                }
            }
        }
    }
}
