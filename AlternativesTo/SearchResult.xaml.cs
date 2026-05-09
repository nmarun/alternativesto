using AlternativesTo.Contracts.AlternativeToServiceReference;
using AlternativesTo.ViewModel;
using MarkedUp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Networking.Connectivity;
using Windows.System;
using Windows.UI.Popups;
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
    public sealed partial class SearchResult : AlternativesTo.Common.LayoutAwarePage
    {
        private readonly AlternativeToServiceClient serviceClient;
        private RootModel _rootModel;
        public SearchResult()
        {
            this.InitializeComponent();
            serviceClient = new AlternativeToServiceClient();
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

        async protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            _rootModel = e.Parameter as RootModel;

            if (!_rootModel.AltContext.HasReturnedFromDetailsPage)
            {
                AlternativeToRequest alternativeToRequest = new AlternativeToRequest();
                alternativeToRequest.IsPopular = _rootModel.AltContext.AlternateSoftwareRequest.IsPopular;
                alternativeToRequest.IsRecent = _rootModel.AltContext.AlternateSoftwareRequest.IsRecent;
                alternativeToRequest.License = _rootModel.AltContext.AlternateSoftwareRequest.License;
                alternativeToRequest.Platform = _rootModel.AltContext.AlternateSoftwareRequest.Platform;
                alternativeToRequest.SoftwareName = _rootModel.AltContext.AlternateSoftwareRequest.SearchText;

                await GetAlternativeSoftware(alternativeToRequest);
                //AlternativeToResponse alternativeToResponse = await FakeSearch();
            }

            if (_rootModel.AltContext.HasReturnedFromDetailsPage)
            {
                _rootModel.AltContext.HasReturnedFromDetailsPage = false;
            }

            if (_rootModel.AltContext.AltSoftwares != null && _rootModel.AltContext.AltSoftwares.Any())
            {
                this.DefaultViewModel["Groups"] = new List<AltContext> { _rootModel.AltContext };
                NoResultsFoundBlock.Visibility = Visibility.Collapsed;
            }
            else
            {
                itemGridView.Visibility = Visibility.Collapsed;
                NoResultsFoundBlock.Visibility = Visibility.Visible;
                NoResultsFoundBlock.Text = string.Format("No results for {0}", _rootModel.AltContext.SearchResultsPageHeader);
            }
            //XmlSerializer xmlSerializer = new XmlSerializer(alternativeToResponse.AlternateSoftwares.GetType());
            //StringWriter textWriter = new StringWriter();

            //xmlSerializer.Serialize(textWriter, alternativeToResponse.AlternateSoftwares);
            //string altSoftwaresXml = textWriter.ToString();
        }

        async private Task GetAlternativeSoftware(AlternativeToRequest alternativeToRequest)
        {
            try
            {
                if (HasInternetConnectivity())
                {
                    progressBar.IsIndeterminate = true;
                    AlternativeToResponse alternativeToResponse = await serviceClient.GetAlternateSoftwareAsync(alternativeToRequest);
                    if (alternativeToResponse.AlternateSoftwares != null && alternativeToResponse.AlternateSoftwares.Any())
                    {
                        _rootModel.AltContext.AltSoftwares = (from alternateSoftware in alternativeToResponse.AlternateSoftwares
                                                              select new ViewModel.SoftwareDetail
                                                              {
                                                                  AvailableOnPlatforms = alternateSoftware.AvailableOnPlatforms,
                                                                  IconUrl = alternateSoftware.IconUrl,
                                                                  Licence = alternateSoftware.License,
                                                                  Name = alternateSoftware.Name,
                                                                  ShortDescription = alternateSoftware.ShortDescription,
                                                                  Url = alternateSoftware.Url,
                                                                  VoteCount = alternateSoftware.VoteCount,
                                                              }).ToList<BaseDetailModel>();

                        if (_rootModel.AltContext.AltSoftwares.Count > 3)
                        {
                            _rootModel.AltContext.AltSoftwares.Insert(2, new AdvertModel());
                        }
                        else
                        {
                            _rootModel.AltContext.AltSoftwares.Add(new AdvertModel());
                        }

                        if (_rootModel.AltContext.AltSoftwares.Count > 10)
                        {
                            _rootModel.AltContext.AltSoftwares.Insert(9, new AdvertModel());
                        }
                        else
                        {
                            _rootModel.AltContext.AltSoftwares.Add(new AdvertModel());
                        }
                    }
                    _rootModel.AltContext.NoAlternatesFound = alternativeToResponse.NoAlternateSoftwareFoundText;
                    progressBar.IsIndeterminate = false;
                }
                else
                {
                    ShowInternetProblemError();
                }
            }
            catch (Exception)
            {
                ShowInternetProblemError();
            }
        }

        //private async System.Threading.Tasks.Task<AlternativeToResponse> FakeSearch()
        //{
        //    const string altSoftwareXml = "<?xml version=\"1.0\" encoding=\"utf-16\"?><ArrayOfSoftwareDetail xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">  <SoftwareDetail>    <AvailableOnPlatforms>Windows, Mac OS X, Linux, Android</AvailableOnPlatforms>    <IconUrl>http://cdn.alternativeto.net/i/1a773e92-62d3-4a37-bcc9-fdf82c518b0c_668.png</IconUrl>    <License>Free for personal use</License>    <Name>avast! Free Antivirus</Name>    <ShortDescription>The world’s most popular antivirus software. Space demand on the hard disk: 153 MB.Our avast! Free Antivirus often outperforms our competitors paid-for products and is th ...</ShortDescription>    <Url>http://alternativeto.net/software/avast-home-edition/</Url>    <VoteCount>455</VoteCount>  </SoftwareDetail>  <SoftwareDetail>    <AvailableOnPlatforms>Windows, Linux</AvailableOnPlatforms>    <IconUrl>http://cdn.alternativeto.net/i/3c0a115e-f48d-4d48-97a0-377e480df16e_3358.png</IconUrl>    <License>Free for personal use</License>    <Name>Avira Free Antivirus</Name>    <ShortDescription>Avira Antivir offers basic protection for your computer against dangerous viruses, worms, spy-ware, Trojans and costly dialers. AntiVir Premium includes MailGuard (POP3 a ...</ShortDescription>    <Url>http://alternativeto.net/software/avira-antivir-personal/</Url>    <VoteCount>244</VoteCount>  </SoftwareDetail>  <SoftwareDetail>    <AvailableOnPlatforms>Windows</AvailableOnPlatforms>    <IconUrl>http://cdn.alternativeto.net/i/c34c0c23-c849-4e72-babf-3eb92ebd8f12.png</IconUrl>    <License>Free for personal use</License>    <Name>AVG Anti-Virus Free Edition</Name>    <ShortDescription>The most popular download on CNET, AVG Free provides basic antivirus and antispyware protection for home users. Virus database updated every day. Includes innovative Link ...</ShortDescription>    <Url>http://alternativeto.net/software/avg-anti-virus/</Url>    <VoteCount>199</VoteCount>  </SoftwareDetail>  <SoftwareDetail>    <AvailableOnPlatforms>Windows, Linux</AvailableOnPlatforms>    <IconUrl>http://cdn.alternativeto.net/i/93dc1d8f-6595-4a68-b94d-b112c983bd2a_2525.png</IconUrl>    <License>Open Source</License>    <Name>PortableApps.com</Name>    <ShortDescription>PortableApps.com Suite™ is a complete collection of portable apps including a web browser, email client, office suite, calendar/scheduler, instant messaging client, antiv ...</ShortDescription>    <Url>http://alternativeto.net/software/portableappscom/</Url>    <VoteCount>162</VoteCount>  </SoftwareDetail>  <SoftwareDetail>    <AvailableOnPlatforms>Windows, Mac OS X, Linux</AvailableOnPlatforms>    <IconUrl>http://cdn.alternativeto.net/i/fa94108e-50fb-44d0-9f05-741754a96d21_15014.png</IconUrl>    <License>Free with limited functionality</License>    <Name>Vuze</Name>    <ShortDescription>Vuze (formerly Azureus) is a free BitTorrent client used to transfer files via the BitTorrent protocol. Vuze is written in Java, and uses the Azureus Engine. In addition  ...</ShortDescription>    <Url>http://alternativeto.net/software/azureus-vuze/</Url>    <VoteCount>156</VoteCount>  </SoftwareDetail>  <SoftwareDetail>    <AvailableOnPlatforms>Windows</AvailableOnPlatforms>    <IconUrl>http://cdn.alternativeto.net/i/df267a0a-bed2-4ae1-9c5a-6d2a469df07a_8088.png</IconUrl>    <License>Free with limited functionality</License>    <Name>COMODO Internet Security</Name>    <ShortDescription>Comodo Internet Security is a free, very voluminous and multi-layered security application that keeps hackers out and personal information in.If you prefer a smaller solu ...</ShortDescription>    <Url>http://alternativeto.net/software/comodo-internet-security/</Url>    <VoteCount>135</VoteCount>  </SoftwareDetail>  <SoftwareDetail>    <AvailableOnPlatforms>Windows, Linux</AvailableOnPlatforms>    <IconUrl>http://cdn.alternativeto.net/i/a5d8e266-2344-40ac-92f5-e5f6b93fa60a_3363.png</IconUrl>    <License>Open Source</License>    <Name>ClamAV</Name>    <ShortDescription>Clam AntiVirus is an open source (GPL) anti-virus toolkit for UNIX, designed especially for e-mail scanning on mail gateways. It provides a number of utilities including  ...</ShortDescription>    <Url>http://alternativeto.net/software/clam-antivirus/</Url>    <VoteCount>55</VoteCount>  </SoftwareDetail>  <SoftwareDetail>    <AvailableOnPlatforms>Windows</AvailableOnPlatforms>    <IconUrl>http://cdn.alternativeto.net/i/11502099-68be-49e8-b82e-c024dc849693_4894.png</IconUrl>    <License>Free with limited functionality</License>    <Name>SUPERAntiSpyware</Name>    <ShortDescription>SUPERAntiSpyware is a software application which can detect and remove spyware, adware, malware, trojans, rogue software, worms, rootkits, parasites and other potentially ...</ShortDescription>    <Url>http://alternativeto.net/software/superantispyware/</Url>    <VoteCount>40</VoteCount>  </SoftwareDetail>  <SoftwareDetail>    <AvailableOnPlatforms>Windows</AvailableOnPlatforms>    <IconUrl>http://cdn.alternativeto.net/i/4cebdd95-a546-407d-8e76-3bce12ff37fe.png</IconUrl>    <License>Open Source</License>    <Name>ClamWin</Name>    <ShortDescription>[Please note that ClamWin Free Antivirus does not include an on-access real-time scanner. You need to manually scan a file in order to detect a virus or spyware.] ClamWin ...</ShortDescription>    <Url>http://alternativeto.net/software/clamwin/</Url>    <VoteCount>38</VoteCount>  </SoftwareDetail>  <SoftwareDetail>    <AvailableOnPlatforms>Windows</AvailableOnPlatforms>    <IconUrl>http://cdn.alternativeto.net/i/5a71153d-df08-48e4-bebb-44fa6b8aae84.png</IconUrl>    <License>Free for personal use</License>    <Name>Ad-Aware</Name>    <ShortDescription>[The Ad-Aware antimalware program has been replaced by Ad-Aware Free Antivirus+: http://alternativeto.net/software/ad-aware-free-antivirus/ ]Ad-Aware was an anti-malware  ...</ShortDescription>    <Url>http://alternativeto.net/software/ad-aware/</Url>    <VoteCount>28</VoteCount>  </SoftwareDetail></ArrayOfSoftwareDetail>";
        //    AlternativeToResponse alternativeToResponse = new AlternativeToResponse();
        //    ObservableCollection<AlternativesTo.Contracts.AlternativeToServiceReference.SoftwareDetail> altSoftwares = new ObservableCollection<AlternativesTo.Contracts.AlternativeToServiceReference.SoftwareDetail>();
        //    XmlSerializer serializer = new XmlSerializer(altSoftwares.GetType());
        //    using (StringReader stringReader = new StringReader(altSoftwareXml))
        //    {
        //        altSoftwares = serializer.Deserialize(stringReader) as ObservableCollection<AlternativesTo.Contracts.AlternativeToServiceReference.SoftwareDetail>;
        //    }
        //    alternativeToResponse.AlternateSoftwares = altSoftwares;
        //    return alternativeToResponse;
        //}

        private void ItemSelected(object sender, ItemClickEventArgs e)
        {
            AnalyticClient.SessionEvent("Seeing details of alternate software in browser");
            AlternativesTo.ViewModel.SoftwareDetail softwareDetail = e.ClickedItem as AlternativesTo.ViewModel.SoftwareDetail;
            // no need to await this call
            Launcher.LaunchUriAsync(new Uri(softwareDetail.Url));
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

        private async void ShowInternetProblemError()
        {
            MessageDialog popup = new MessageDialog("There seems to be an issue with your internet connection. Please verify and then try again.", "Internet connectivity issue");
            popup.Commands.Add(new UICommand("Ok"));
            await popup.ShowAsync();
        }
    }
}
