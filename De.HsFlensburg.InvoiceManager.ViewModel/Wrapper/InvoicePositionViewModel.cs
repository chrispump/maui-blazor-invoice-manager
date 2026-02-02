using De.HsFlensburg.InvoiceManager.Models;
using De.HsFlensburg.InvoiceManager.ViewModels.Core;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Wrapper
{
    public class InvoicePositionViewModel : ViewModelBase<InvoicePosition>
    {
        public int Id
        {
            get => Model.Id;
            set => Model.Id = value;
        }
        public string Text
        {
            get => Model.Text;
            set => Model.Text = value;
        }
        public int Quantity
        {
            get => Model.Quantity;
            set => Model.Quantity = value;
        }

        public string Unit
        {
            get => Model.Unit;
            set => Model.Unit = value;
        }

        public int Tax
        {
            get => Model.Tax;
            set => Model.Tax = value;
        }
        public double Price
        {
            get => Model.Price;
            set => Model.Price = value;
        }

        public override void NewModelAssigned() { }

        public double GetTotalNet() => Price * Quantity;

        public double GetTotalGross() => GetTotalNet() * Tax / 100;
    }
}
