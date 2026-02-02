using System.ComponentModel;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Core
{
    public abstract class ViewModelBase<TypeOfModel> : INotifyPropertyChanged,
         IViewModel<TypeOfModel> where TypeOfModel : new()
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private TypeOfModel model;
        public TypeOfModel Model
        {
            get
            {
                return model;
            }
            set
            {
                model = value;
                try
                {
                    NewModelAssigned();
                }
                catch (Exception e)
                {

                }

            }
        }
        public ViewModelBase(TypeOfModel modelObject)
        {
            Model = modelObject;
            var modelPropChanged = Model as INotifyPropertyChanged;
            if (modelPropChanged != null)
            {
                modelPropChanged.PropertyChanged += OnPropertyChangedInModel;
            }
        }
        public ViewModelBase()
        {
            Model = new TypeOfModel();
            var modelPropChanged = Model as INotifyPropertyChanged;
            if (modelPropChanged != null)
            {
                modelPropChanged.PropertyChanged += OnPropertyChangedInModel;
            }
        }
        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        public abstract void NewModelAssigned();

        private void OnPropertyChangedInModel(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(e.PropertyName);
        }
    }
}