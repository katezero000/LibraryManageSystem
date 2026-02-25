using System.Configuration;
using System.Data;
using System.Windows;
using Prism.Ioc;
using Prism.Unity;
using Prism.Mvvm;
using LibraryManageSystem.Service;

namespace LibraryManageSystem
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void OnInitialized()
        {
            var loginWindow = Container.Resolve<View.LoginWindow>();
            if (loginWindow.ShowDialog() == true)
            {
                base.OnInitialized();
            }
            else
            {
                Application.Current.Shutdown();
            }
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<ILibraryService, LibraryService>();
            
            containerRegistry.RegisterForNavigation<View.DashboardView, ViewModel.DashboardViewModel>();
            containerRegistry.RegisterForNavigation<View.BookManageView, ViewModel.BookManageViewModel>();
            containerRegistry.RegisterForNavigation<View.MemberManageView, ViewModel.MemberManageViewModel>();
            containerRegistry.RegisterForNavigation<View.BorrowView, ViewModel.BorrowViewModel>();
            containerRegistry.RegisterForNavigation<View.ReturnView, ViewModel.ReturnViewModel>();
        }

        protected override void ConfigureViewModelLocator()
        {
            base.ConfigureViewModelLocator();
            ViewModelLocationProvider.Register<MainWindow, ViewModel.MainViewModel>();
            ViewModelLocationProvider.Register<View.DashboardView, ViewModel.DashboardViewModel>();
            ViewModelLocationProvider.Register<View.BookManageView, ViewModel.BookManageViewModel>();
            ViewModelLocationProvider.Register<View.MemberManageView, ViewModel.MemberManageViewModel>();
            ViewModelLocationProvider.Register<View.BorrowView, ViewModel.BorrowViewModel>();
            ViewModelLocationProvider.Register<View.ReturnView, ViewModel.ReturnViewModel>();
        }
    }
}
