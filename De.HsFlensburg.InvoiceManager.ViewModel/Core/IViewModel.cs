using System.ComponentModel;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Core
{
    public interface IViewModel<TypeOfModel> : INotifyPropertyChanged
    {
        TypeOfModel Model { get; set; }

        void NewModelAssigned();
    }
}