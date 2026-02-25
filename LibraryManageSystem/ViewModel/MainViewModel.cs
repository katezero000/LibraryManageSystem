using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Prism.Commands;
using Prism.Regions;

namespace LibraryManageSystem.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IRegionManager _regionManager;
        private bool _isEnglish = false;

        public DelegateCommand<string> NavigateCommand { get; private set; }
        public DelegateCommand SwitchLanguageCommand { get; private set; }

        public MainViewModel(IRegionManager regionManager)
        {
            _regionManager = regionManager;
            NavigateCommand = new DelegateCommand<string>(Navigate);
            SwitchLanguageCommand = new DelegateCommand(SwitchLanguage);

            // Navigate to Dashboard by default
            _regionManager.RegisterViewWithRegion("MainRegion", typeof(View.DashboardView));
        }

        private void Navigate(string navigatePath)
        {
            if (navigatePath != null)
            {
                _regionManager.RequestNavigate("MainRegion", navigatePath);
            }
        }

        private void SwitchLanguage()
        {
            _isEnglish = !_isEnglish;
            var dict = new ResourceDictionary();
            if (_isEnglish)
            {
                dict.Source = new Uri("Resources/Lang.en-US.xaml", UriKind.Relative);
            }
            else
            {
                dict.Source = new Uri("Resources/Lang.zh-CN.xaml", UriKind.Relative);
            }

            // Find and replace the language dictionary
            var appDicts = Application.Current.Resources.MergedDictionaries;
            var oldDict = appDicts.FirstOrDefault(d => d.Source != null && d.Source.OriginalString.StartsWith("Resources/Lang."));
            if (oldDict != null)
            {
                appDicts.Remove(oldDict);
            }
            appDicts.Add(dict);
        }
    }
}
