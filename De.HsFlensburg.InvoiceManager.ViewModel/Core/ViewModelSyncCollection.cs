using De.HsFlensburg.InvoiceManager.Models.Core;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace De.HsFlensburg.InvoiceManager.ViewModels.Core
{
    public abstract class ViewModelSyncCollection
        <TypeViewModel, TypeModel, TypeModelCollection> :
        ObservableCollection<TypeViewModel>, IViewModel<TypeModelCollection>
        where TypeModelCollection : ObservableCollection<TypeModel>, new()
        where TypeModel : ICollectable, new() // Ergänzung ICollectable
        where TypeViewModel : class, IViewModel<TypeModel>, INotifyPropertyChanged, new()
    {
        private bool syncDisabled = false;
        private TypeModelCollection model;
        public TypeModelCollection Model
        {
            get
            {
                return model;
            }
            set
            {
                Clear();
                model = value;
                WrappListItems();
                NewModelAssigned();
                OnPropertyChanged("Model");
                model.CollectionChanged += ModelCollectionChanged;
            }
        }
        private void WrappListItems()
        {
            syncDisabled = true;
            foreach (var element in model)
            {
                TypeViewModel wrapper = new TypeViewModel();
                wrapper.Model = element;
                Add(wrapper);
            }
            syncDisabled = false;
        }
        //protected abstract void SyncProperties(TypeModelCollection value);
        public ViewModelSyncCollection()
        {
            model = new TypeModelCollection();
            CollectionChanged += ViewModelCollectionChanged;
            model.CollectionChanged += ModelCollectionChanged;
        }
        public ViewModelSyncCollection(TypeModelCollection modelCollection)
        {
            model = modelCollection;
            CollectionChanged += ViewModelCollectionChanged;
            model.CollectionChanged += ModelCollectionChanged;
            WrappListItems();
        }
        private void ViewModelCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (syncDisabled) return;
            syncDisabled = true;

            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    foreach (var model in e.NewItems.OfType<TypeViewModel>().Select(v => v.Model).OfType<TypeModel>())
                        Model.Add(model);
                    break;
                case NotifyCollectionChangedAction.Remove:
                    foreach (var model in e.OldItems.OfType<TypeViewModel>().Select(v => v.Model).OfType<TypeModel>())
                    {
                        // Implentierung von ICollectable ermöglicht Zugriff auf Model-ID zum Vergleich 
                        // der entfernten Objekte mit den zu entfernden Objekten im Model.
                        // Da ObservableCollections nicht polymorph sind, findet eine Typwumwandlung statt,
                        // bei der das gleiche Objekt mit neuer Referenz im ViewModel erzeugt wird und dadurch nicht
                        // mit der ursprünglichen Implementierung dieser Klasse gefunden werden kann.
                        // Diese Lösung ist günstiger als einer DeepEquals Methode.
                        var found = Model.First(x => x.Id == model.Id);
                        Model.Remove(found);
                    }
                    break;
                case NotifyCollectionChangedAction.Reset:
                    Model.Clear();
                    break;
            }
            syncDisabled = false;
        }
        private void ModelCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (syncDisabled) return;
            syncDisabled = true;

            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    foreach (var model in e.NewItems.OfType<TypeModel>())
                    {
                        var temp = new TypeViewModel();
                        temp.Model = model;
                        Add(temp);
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    foreach (var model in e.OldItems.OfType<TypeModel>())
                    {
                        Remove(GetViewModelOfModel(model));
                    }

                    break;
                case NotifyCollectionChangedAction.Reset:
                    Clear();
                    break;
            }
            syncDisabled = false;
        }
        private TypeViewModel GetViewModelOfModel(TypeModel client)
        {
            foreach (TypeViewModel cvm in this)
            {
                if (cvm.Model.Equals(client)) return cvm;
            }
            return null;
        }
        protected void OnPropertyChanged(string propertyName)
        {
            OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }
        public abstract void NewModelAssigned();
    }
}