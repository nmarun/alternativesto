using AlternativesTo.Common;
using AlternativesTo.Contracts.AlternativeToServiceReference;
using AlternativesTo.Repository;
using AlternativesTo.ViewModel;
using MarkedUp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Windows.ApplicationModel.Search;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Networking.Connectivity;
using Windows.System;
using Windows.UI.ApplicationSettings;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Grouped Items Page item template is documented at http://go.microsoft.com/fwlink/?LinkId=234231

namespace AlternativesTo
{
    /// <summary>
    /// A page that displays a grouped collection of items.
    /// </summary>
    public sealed partial class HomePage : AlternativesTo.Common.LayoutAwarePage
    {
        private const string RecentSearches = "Your recent searches";
        private const string CustomSearchImagePath = "Assets/Images/IconSearch.png";
        private const string RecentSoftwareImagePath = "Assets/Images/IconRecent.png";
        private const string PopularSoftwareImagePath = "Assets/Images/IconPopular.png";
        private const string CustomSearchSmallImagePath = "Assets/Images/IconSearchSmall.png";
        private const string RecentSoftwareSmallImagePath = "Assets/Images/IconRecentSmall.png";
        private const string PopularSoftwareSmallImagePath = "Assets/Images/IconPopularSmall.png";

        private SettingsPane appSettings;
        private RootModel _rootModel;
        private Rect windowBounds;

        public static HomePage Current;

        public HomePage()
        {
            this.InitializeComponent();

            Current = this;
            Loaded += HomePage_Loaded;

            windowBounds = Window.Current.Bounds;
        }

        void HomePage_Loaded(object sender, RoutedEventArgs e)
        {
            SetPlatforms();
            SetLicences();
            appSettings = SettingsPane.GetForCurrentView();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (_rootModel == null)
            {
                _rootModel = AddQuickLinks();
                _rootModel.AltContext = new AltContext();
            }

            if (ModelRepository.RecentSearchItems != null && ModelRepository.RecentSearchItems.Any())
            {
                Category recentSearchCategory = GetRecentSearchCategory();
                if (recentSearchCategory != null)
                {
                    recentSearchCategory.MatchingItems = ModelRepository.RecentSearchItems;
                }
                else
                {
                    _rootModel.Categories.Add(new Category
                    {
                        CategoryName = RecentSearches,
                        MatchingItems = ModelRepository.RecentSearchItems,
                    });
                }
            }
            DefaultViewModel["Groups"] = _rootModel.Categories;
        }

        /// <summary>
        /// Populates the page with content passed during navigation.  Any saved state is also
        /// provided when recreating a page from a prior session.
        /// </summary>
        /// <param name="navigationParameter">The parameter value passed to
        /// <see cref="Frame.Navigate(Type, Object)"/> when this page was initially requested.
        /// </param>
        /// <param name="pageState">A dictionary of state preserved by this page during an earlier
        /// session.  This will be null the first time a page is visited.</param>
        protected override void LoadState(Object navigationParameter, Dictionary<String, Object> pageState)
        {
            // TODO: Assign a collection of bindable groups to this.DefaultViewModel["Groups"]
        }

        private Category GetRecentSearchCategory()
        {
            return _rootModel.Categories.ToList().Find(category => category.CategoryName == RecentSearches);
        }

        private RootModel AddQuickLinks()
        {
            RootModel searchPageModel = new RootModel();
            Category quickLinkCategory = new Category
            {
                CategoryName = "Quick Links",
            };

            QuickLink quickLink = new QuickLink("Custom Search", CustomSearchImagePath, CustomSearchSmallImagePath);
            quickLinkCategory.MatchingItems.Add(quickLink);

            if (HasInternetConnectivity())
            {
                quickLinkCategory.MatchingItems.Add(new AdvertLink());
            }

            quickLink = new QuickLink("Recent Software", RecentSoftwareImagePath, RecentSoftwareSmallImagePath);
            quickLinkCategory.MatchingItems.Add(quickLink);

            quickLink = new QuickLink("Popular Software", PopularSoftwareImagePath, PopularSoftwareSmallImagePath);
            quickLinkCategory.MatchingItems.Add(quickLink);

            searchPageModel.Categories.Add(quickLinkCategory);

            return searchPageModel;
        }


        private bool HasInternetConnectivity()
        {
            try
            {
                ConnectionProfile internetConnectionProfile = NetworkInformation.GetInternetConnectionProfile();
                if (internetConnectionProfile == null)
                {
                    return false;
                }

                switch (internetConnectionProfile.GetNetworkConnectivityLevel())
                {
                    case NetworkConnectivityLevel.None:
                    case NetworkConnectivityLevel.LocalAccess:
                    case NetworkConnectivityLevel.ConstrainedInternetAccess:
                        return false;
                    case NetworkConnectivityLevel.InternetAccess:
                        return true;
                    default:
                        return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }


        private void ItemSelected(object sender, ItemClickEventArgs e)
        {
            MatchingItem selectedItem = e.ClickedItem as MatchingItem;
            if (selectedItem is QuickLink)
            {
                if (selectedItem.Title == "Custom Search")
                {
                    ShowCustomSearchPopup();
                }
                else if (selectedItem.Title == "Recent Software")
                {
                    AnalyticClient.InputFormSubmitted(Frame.CurrentSourcePageType.Name, "Search recent software");

                    _rootModel.AltContext.SearchResultsPageHeader = selectedItem.Title;
                    AlternateSoftwareRequest alternateSoftwareRequest = CreateAlternateSoftwareRequest(false, true, string.Empty, string.Empty, string.Empty);
                    SetSearchResultsPageHeader(alternateSoftwareRequest);
                    NavigateToSearchResultsPage(alternateSoftwareRequest);

                }
                else if (selectedItem.Title == "Popular Software")
                {
                    AnalyticClient.InputFormSubmitted(Frame.CurrentSourcePageType.Name, "Search popular software");

                    _rootModel.AltContext.SearchResultsPageHeader = selectedItem.Title;
                    AlternateSoftwareRequest alternateSoftwareRequest = CreateAlternateSoftwareRequest(true, false, string.Empty, string.Empty, string.Empty);
                    SetSearchResultsPageHeader(alternateSoftwareRequest);
                    NavigateToSearchResultsPage(alternateSoftwareRequest);

                }
            }
            else if (selectedItem is CustomSearch)
            {
                CustomSearch customSearch = selectedItem as CustomSearch;
                ModelRepository.InsertNewOrUpdatePositionAsync(customSearch);

                _rootModel.AltContext.AlternateSoftwareRequest = customSearch.AlternateSoftwareRequest;
                SetSearchResultsPageHeader(customSearch.AlternateSoftwareRequest);

                Frame.Navigate(typeof(SearchResult), _rootModel);
            }
        }

        private void ShowCustomSearchPopup()
        {
            if (!CustomSearchPopup.IsOpen)
            {
                CustomSearchBox.Focus(FocusState.Programmatic);
                CustomSearchPopup.IsOpen = true;
            }
        }

        private void CustomSearchBoxKeyDown(object sender, KeyRoutedEventArgs e)
        {
            // textbox, recent and popular are exclusive operations
            bool isChecked = GetRecent.IsChecked ?? false;
            if (isChecked)
            {
                GetRecent.IsChecked = false;
            }

            isChecked = GetPopular.IsChecked ?? false;
            if (isChecked)
            {
                GetPopular.IsChecked = false;
            }

            if (CustomSearchBox.Text.Length > 0 && e.Key == VirtualKey.Enter)
            {
                AnalyticClient.InputFormSubmitted(Frame.CurrentSourcePageType.Name, "Custom search performed");

                // if user has pressed enter after typing some text
                // it means that both the checkboxes will be unchecked
                // so passing false directly here
                CustomSearchPopup.IsOpen = false;
                string platform = (PlatformComboBox.SelectedItem as ComboboxItem).Identifier;
                string licence = (LicenceComboBox.SelectedItem as ComboboxItem).Identifier;
                AlternateSoftwareRequest alternateSoftwareRequest = CreateAlternateSoftwareRequest(false, false, CustomSearchBox.Text, platform, licence);
                SetSearchResultsPageHeader(alternateSoftwareRequest);
                SaveSearchItem(alternateSoftwareRequest);
                NavigateToSearchResultsPage(alternateSoftwareRequest);
            }
        }

        private void SetSearchResultsPageHeader(AlternateSoftwareRequest alternateSoftwareRequest)
        {
            // Recent {licence} softwares on {platform} 
            // Popular {licence} softwares on {platform} 
            // Alternates for {licence} {text} on {platform}
            StringBuilder pageHeaderBuilder = new StringBuilder();
            if (alternateSoftwareRequest.IsRecent)
            {
                pageHeaderBuilder.Append("Recent ");

                if (!string.IsNullOrEmpty(alternateSoftwareRequest.License))
                {
                    pageHeaderBuilder.AppendFormat("{0} ", alternateSoftwareRequest.License);
                }
                pageHeaderBuilder.Append("softwares");

                if (!string.IsNullOrEmpty(alternateSoftwareRequest.Platform))
                {
                    pageHeaderBuilder.AppendFormat(" on {0}", alternateSoftwareRequest.Platform);
                }
            }

            else if (alternateSoftwareRequest.IsPopular)
            {
                pageHeaderBuilder.Append("Popular ");

                if (!string.IsNullOrEmpty(alternateSoftwareRequest.License))
                {
                    pageHeaderBuilder.AppendFormat("{0} ", alternateSoftwareRequest.License);
                }
                pageHeaderBuilder.Append("softwares");

                if (!string.IsNullOrEmpty(alternateSoftwareRequest.Platform))
                {
                    pageHeaderBuilder.AppendFormat(" on {0} ", alternateSoftwareRequest.Platform);
                }
            }
            else if (!string.IsNullOrEmpty(alternateSoftwareRequest.SearchText))
            {
                if (!string.IsNullOrEmpty(alternateSoftwareRequest.License))
                {
                    pageHeaderBuilder.AppendFormat("{0} alternates for {1} ", alternateSoftwareRequest.License.ToProperCase(),
                        alternateSoftwareRequest.SearchText);
                }
                else
                {
                    pageHeaderBuilder.AppendFormat("Alternates for {0} ", alternateSoftwareRequest.SearchText);
                }
                if (!string.IsNullOrEmpty(alternateSoftwareRequest.Platform))
                {
                    pageHeaderBuilder.AppendFormat("on {0}", alternateSoftwareRequest.Platform);
                }
            }

            _rootModel.AltContext.SearchResultsPageHeader = pageHeaderBuilder.ToString();
        }

        private void ClearHistoryAppBarClick(object sender, RoutedEventArgs e)
        {
            ShowClearHistoryPopup();
        }

        private void CustomSearchTapped(object sender, TappedRoutedEventArgs e)
        {
            bool isPopular = GetPopular.IsChecked ?? false;
            bool isRecent = GetRecent.IsChecked ?? false;
            string searchText = CustomSearchBox.Text;
            if (isPopular || isRecent || searchText.Length > 0)
            {
                AnalyticClient.InputFormSubmitted(Frame.CurrentSourcePageType.Name, "Custom search performed");

                CustomSearchPopup.IsOpen = false;
                string platform = (PlatformComboBox.SelectedItem as ComboboxItem).Identifier;
                string licence = (LicenceComboBox.SelectedItem as ComboboxItem).Identifier;
                AlternateSoftwareRequest alternateSoftwareRequest = CreateAlternateSoftwareRequest(isPopular, isRecent, searchText, platform, licence);
                SetSearchResultsPageHeader(alternateSoftwareRequest);
                SaveSearchItem(alternateSoftwareRequest);
                NavigateToSearchResultsPage(alternateSoftwareRequest);
            }
        }

        private void ShowCustomSearchAppBarClick(object sender, RoutedEventArgs e)
        {
            ShowCustomSearchPopup();
        }

        private AlternateSoftwareRequest CreateAlternateSoftwareRequest(bool isPopular, bool isRecent, string searchText, string platform, string license)
        {
            AlternateSoftwareRequest alternateSoftwareRequest = new AlternateSoftwareRequest();
            alternateSoftwareRequest.IsPopular = isPopular;
            alternateSoftwareRequest.IsRecent = isRecent;
            alternateSoftwareRequest.SearchText = searchText;
            alternateSoftwareRequest.Platform = platform;
            alternateSoftwareRequest.License = license;

            return alternateSoftwareRequest;
        }

        private void NavigateToSearchResultsPage(AlternateSoftwareRequest alternateSoftwareRequest)
        {
            _rootModel.AltContext.AlternateSoftwareRequest = alternateSoftwareRequest;
            Frame.Navigate(typeof(SearchResult), _rootModel);
        }

        private void SetPlatforms()
        {
            List<ComboboxItem> platforms = new List<ComboboxItem>
            {
                new ComboboxItem { Name= "-Any-", Identifier= "" },
                new ComboboxItem { Name= "Android", Identifier= "android" },
                new ComboboxItem { Name= "Android Tablet", Identifier= "android-tablet" },
                new ComboboxItem { Name= "Blackberry", Identifier= "blackberry" },
                new ComboboxItem { Name= "HP webOS", Identifier= "palm-pre" },
                new ComboboxItem { Name= "iPad", Identifier= "ipad" },
                new ComboboxItem { Name= "iPhone", Identifier= "iphone" },
                new ComboboxItem { Name= "Java (Mobile)", Identifier= "java" },
                new ComboboxItem { Name= "Linux", Identifier= "linux" },
                new ComboboxItem { Name= "Mac OS X", Identifier= "mac" },
                new ComboboxItem { Name= "Online", Identifier= "online" },
                new ComboboxItem { Name= "Symbian S60", Identifier= "symbian-s60" },
                new ComboboxItem { Name= "Windows", Identifier= "windows"},
                new ComboboxItem { Name= "Windows Phone", Identifier= "windows-phone" },
                new ComboboxItem { Name= "Windows Metro", Identifier= "windows-metro" },
                new ComboboxItem { Name= "Windows Mobile", Identifier= "windows-mobile" },
            };
            PlatformComboBox.ItemsSource = platforms;
            PlatformComboBox.SelectedIndex = 0;
        }

        private void SetLicences()
        {
            List<ComboboxItem> licences = new List<ComboboxItem>
            {
                new ComboboxItem { Name = "-Any-", Identifier="" },
                new ComboboxItem { Name = "Commercial", Identifier="commercial" },
                new ComboboxItem { Name = "Free", Identifier="free" },
                new ComboboxItem { Name = "OpenSource", Identifier="opensource" },
            };
            LicenceComboBox.ItemsSource = licences;
            LicenceComboBox.SelectedIndex = 0;
        }

        internal void ProcessSearchQuery(string queryText)
        {
            AnalyticClient.SearchRequested(Frame.CurrentSourcePageType.Name, "Search contract invoked");

            AlternateSoftwareRequest alternateSoftwareRequest = CreateAlternateSoftwareRequest(false, false, queryText, string.Empty, string.Empty);
            SetSearchResultsPageHeader(alternateSoftwareRequest);
            SaveSearchItem(alternateSoftwareRequest);
            NavigateToSearchResultsPage(alternateSoftwareRequest);
        }

        private void SaveSearchItem(AlternateSoftwareRequest alternateSoftwareRequest)
        {
            CustomSearch customSearch = new CustomSearch(_rootModel.AltContext.SearchResultsPageHeader, CustomSearchImagePath, CustomSearchSmallImagePath, alternateSoftwareRequest);
            ModelRepository.InsertNewOrUpdatePositionAsync(customSearch);
        }

        private void GetRecentChecked(object sender, RoutedEventArgs e)
        {
            if (CustomSearchBox.Text != string.Empty)
            {
                CustomSearchBox.Text = string.Empty;
            }

            bool isChecked = GetPopular.IsChecked ?? false;
            if (isChecked)
            {
                GetPopular.IsChecked = false;
            }
        }

        private void GetPopularChecked(object sender, RoutedEventArgs e)
        {
            if (CustomSearchBox.Text != string.Empty)
            {
                CustomSearchBox.Text = string.Empty;
            }

            bool isChecked = GetRecent.IsChecked ?? false;
            if (isChecked)
            {
                GetRecent.IsChecked = false;
            }
        }

        private void ShowClearHistoryPopup()
        {
            if (!ClearHistory.IsOpen)
            {
                ClearHistory.IsOpen = true;
            }
        }

        async private void YesClearHistory(object sender, RoutedEventArgs e)
        {
            AnalyticClient.InputFormSubmitted(Frame.CurrentSourcePageType.Name, "Clear history");

            Category recentSearchCategory = _rootModel.Categories.ToList().Find(category => category.CategoryName == "Your recent searches");
            if (recentSearchCategory != null)
            {
                recentSearchCategory.MatchingItems.Clear();
                _rootModel.Categories.Remove(recentSearchCategory);
                await ModelRepository.SaveRecentSearchesAsync(recentSearchCategory.MatchingItems);
            }
            ClearHistory.IsOpen = false;
        }

        private void CancelClearHistory(object sender, RoutedEventArgs e)
        {
            ClearHistory.IsOpen = false; ;
        }
    }
}
