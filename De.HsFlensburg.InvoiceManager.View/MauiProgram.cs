using CommunityToolkit.Maui;
using De.HsFlensburg.InvoiceManager.ViewModels;
using De.HsFlensburg.InvoiceManager.ViewModels.Wrapper;
using Microsoft.Extensions.Logging;
using MudBlazor.Services;


namespace De.HsFlensburg.InvoiceManager.Views
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .RegisterServices()
                .RegisterDevEnvironment()
                .RegisterViewModels();

            return builder.Build();
        }

        public static MauiAppBuilder RegisterDevEnvironment(this MauiAppBuilder builder)
        {
 #if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
 #endif
            return builder;
        }

        public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
        {

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddMudServices();

            return builder;
        }

        public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
        {
            // ViewModels
            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<ListCustomersViewModel>();
            builder.Services.AddTransient<ListInvoicesViewModel>();
            builder.Services.AddTransient<NewCustomerViewModel>();
            builder.Services.AddTransient<NewInvoiceViewModel>();
            builder.Services.AddTransient<ShowCustomerViewModel>();
            builder.Services.AddTransient<ShowInvoiceViewModel>();
            builder.Services.AddTransient<SettingsPageViewModel>();

            // Wrapper
            builder.Services.AddSingleton<AppViewModel>();

            return builder;
        }

    }


}