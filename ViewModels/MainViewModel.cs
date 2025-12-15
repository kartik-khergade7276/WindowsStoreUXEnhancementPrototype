
using System.Collections.ObjectModel;
using WindowsStoreUX.Models;

namespace WindowsStoreUX.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<AppItem> FeaturedApps { get; }

        public MainViewModel()
        {
            FeaturedApps = new ObservableCollection<AppItem>
            {
                new AppItem { Name = "Photos Pro", Description = "Advanced photo editing experience", Rating = "⭐ 4.7" },
                new AppItem { Name = "Music Stream", Description = "High quality music streaming app", Rating = "⭐ 4.5" },
                new AppItem { Name = "Productivity Plus", Description = "Boost productivity with smart tools", Rating = "⭐ 4.8" }
            };
        }
    }
}
