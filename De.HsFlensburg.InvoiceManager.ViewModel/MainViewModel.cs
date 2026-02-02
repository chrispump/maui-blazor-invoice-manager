using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using De.HsFlensburg.InvoiceManager.Models;
using De.HsFlensburg.InvoiceManager.Services.SerializationService;
using De.HsFlensburg.InvoiceManager.ViewModels.Wrapper;
using System.Diagnostics;

namespace De.HsFlensburg.InvoiceManager.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {

        private readonly ModelFileHandler modelFileHandler;

        [ObservableProperty]
        private AppViewModel app;

        public MainViewModel(AppViewModel app) {
            App = app;
            modelFileHandler = new ModelFileHandler();
        }

        [RelayCommand]
        public void LoadData(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                {
                    path = App.Settings.DataPath;
                }

                App.Model = modelFileHandler.ReadModelFromFile<App>(path);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        [RelayCommand]
        public void SaveData(string path) {
            if(string.IsNullOrEmpty(path))
            {
                path = App.Settings.DataPath;
            }

            modelFileHandler.WriteModelToFile(path, App.Model);
        }
    }
}
