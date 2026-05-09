using AlternativesTo.Common;
using AlternativesTo.Repository;
using MarkedUp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.ApplicationModel.Search;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Graphics.Display;
using Windows.System;
using Windows.UI.ApplicationSettings;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Navigation;

// The Grid App template is documented at http://go.microsoft.com/fwlink/?LinkId=234226

namespace AlternativesTo
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    sealed partial class App : Application
    {
        // This is the container that will hold our custom content.
        private Popup settingsPopup;

        private bool _doneLoad = false;

        // Used to determine the correct height to ensure our custom UI fills the screen.
        private Rect windowBounds;

        private const double settingsWidth = 346;

        /// <summary>
        /// Initializes the singleton Application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();
            this.Suspending += OnSuspending;
            DisplayProperties.OrientationChanged +=DisplayProperties_OrientationChanged;
        }

        private void DisplayProperties_OrientationChanged(object sender)
        {
            AnalyticClient.SessionEvent(string.Format("App is running in {0} mode", DisplayProperties.CurrentOrientation.ToString()));
        }

        /// <summary>
        /// Invoked when the application is launched normally by the end user.  Other entry points
        /// will be used when the application is launched to open a specific file, to display
        /// search results, and so forth.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            AnalyticClient.SessionEvent(string.Format("App is running in {0} mode", DisplayProperties.CurrentOrientation.ToString()));
            EnsureAppActivated(args);
        }

        async private void EnsureAppActivated(IActivatedEventArgs args)
        {
            MarkedUp.AnalyticClient.Initialize("ce9696a1-798d-4301-b9e3-dcc1314544ab");
            if (!_doneLoad)
            {
                await ModelRepository.LoadRecentSearchCategoryModelAsyc();
                _doneLoad = true;
            }

            Frame rootFrame = Window.Current.Content as Frame;

            windowBounds = Window.Current.Bounds;

            // Do not repeat app initialization when the Window already has content,
            // just ensure that the window is active
            if (rootFrame == null)
            {
                // Create a Frame to act as the navigation context and navigate to the first page
                rootFrame = new Frame();

                //////Associate the frame with a SuspensionManager key                                
                //SuspensionManager.RegisterFrame(rootFrame, "AppFrame");

                //if (args.PreviousExecutionState == ApplicationExecutionState.Terminated)
                //{
                //    // Restore the saved session state only when appropriate
                //    try
                //    {
                //        await SuspensionManager.RestoreAsync();
                //    }
                //    catch (SuspensionManagerException)
                //    {
                //        //Something went wrong restoring state.
                //        //Assume there is no state and continue
                //    }
                //}

                // Place the frame in the current Window
                Window.Current.Content = rootFrame;
            }

            if (rootFrame.Content == null)
            {
                // When the navigation stack isn't restored navigate to the first page,
                // configuring the new page by passing required information as a navigation
                // parameter
                if (!rootFrame.Navigate(typeof(HomePage)))
                {
                    throw new Exception("Failed to create initial page");
                }
            }
            // Ensure the current window is active
            Window.Current.Activate();
        }

        /// <summary>
        /// Invoked when application execution is being suspended.  Application state is saved
        /// without knowing whether the application will be terminated or resumed with the contents
        /// of memory still intact.
        /// </summary>
        /// <param name="sender">The source of the suspend request.</param>
        /// <param name="e">Details about the suspend request.</param>
        async private void OnSuspending(object sender, SuspendingEventArgs e)
        {
            var deferral = e.SuspendingOperation.GetDeferral();
            // call this to make sure all save tasks are completed
            // before the app suspends
            await ModelRepository.CompleteAllOutstandingSaveWorkAsync();
            deferral.Complete();
        }

        protected override void OnWindowCreated(WindowCreatedEventArgs args)
        {
            base.OnWindowCreated(args);

            SettingsPane.GetForCurrentView().CommandsRequested += App_CommandsRequested;
            
            // enabling this feature interferes with the normal flow of the application
            // when entering some text inside a textbox, the search page appears
            // and hides the popup
            // does not make sense having this feature enabled
            //SearchPane.GetForCurrentView().ShowOnKeyboardInput = true;
        }

        void App_CommandsRequested(SettingsPane sender, SettingsPaneCommandsRequestedEventArgs args)
        {
            UICommandInvokedHandler handler = new UICommandInvokedHandler(onSettingsCommand);

            SettingsCommand generalCommand = new SettingsCommand("Help", "Help", handler);
            args.Request.ApplicationCommands.Add(generalCommand);

            generalCommand = new SettingsCommand("About", "About", handler);
            args.Request.ApplicationCommands.Add(generalCommand);

            generalCommand = new SettingsCommand("Privacy", "Privacy", handler);
            args.Request.ApplicationCommands.Add(generalCommand);
        }

        /// <summary>
        /// This the event handler for the "Defaults" button added to the settings charm. This method
        /// is responsible for creating the Popup window will use as the container for our settings Flyout.
        /// The reason we use a Popup is that it gives us the "light dismiss" behavior that when a user clicks away 
        /// from our custom UI it just dismisses.  This is a principle in the Settings experience and you see the
        /// same behavior in other experiences like AppBar. 
        /// </summary>
        /// <param name="command"></param>
        void onSettingsCommand(IUICommand command)
        {
            // Create a Popup window which will contain our flyout.
            settingsPopup = new Popup();
            settingsPopup.Closed += OnPopupClosed;
            Window.Current.Activated += OnWindowActivated;
            settingsPopup.IsLightDismissEnabled = true;
            settingsPopup.Width = settingsWidth;
            settingsPopup.Height = windowBounds.Height;

            // Add the proper animation for the panel.
            settingsPopup.ChildTransitions = new TransitionCollection();
            settingsPopup.ChildTransitions.Add(new PaneThemeTransition()
            {
                Edge = (SettingsPane.Edge == SettingsEdgeLocation.Right) ?
                       EdgeTransitionLocation.Right :
                       EdgeTransitionLocation.Left
            });

            // Create a SettingsFlyout the same dimenssions as the Popup.
            if (command.Id.ToString() == "Help")
            {
                Help helpPane = new Help();
                helpPane.Width = settingsWidth;
                helpPane.Height = windowBounds.Height;

                // Place the SettingsFlyout inside our Popup window.
                settingsPopup.Child = helpPane;
            }
            else if (command.Id.ToString() == "About")
            {
                About aboutPane = new About();
                aboutPane.Width = settingsWidth;
                aboutPane.Height = windowBounds.Height;

                // Place the SettingsFlyout inside our Popup window.
                settingsPopup.Child = aboutPane;
            }
            else if (command.Id.ToString() == "Privacy")
            {
                string url = "http://services.arunmahendrakar.com/AlternativesToPrivacy.html";
                // no need to await this call
                Launcher.LaunchUriAsync(new Uri(url));
            }

            // Let's define the location of our Popup.
            settingsPopup.SetValue(Canvas.LeftProperty, SettingsPane.Edge == SettingsEdgeLocation.Right ? windowBounds.Width - settingsWidth : 0);
            settingsPopup.SetValue(Canvas.TopProperty, 0);
            settingsPopup.IsOpen = true;
        }

        private void OnWindowActivated(object sender, Windows.UI.Core.WindowActivatedEventArgs e)
        {
            if (e.WindowActivationState == Windows.UI.Core.CoreWindowActivationState.Deactivated)
            {
                settingsPopup.IsOpen = false;
            }
        }

        private void OnPopupClosed(object sender, object e)
        {
            Window.Current.Activated -= OnWindowActivated;
        }

        protected override void OnSearchActivated(SearchActivatedEventArgs args)
        {
            AnalyticClient.SessionEvent(string.Format("App is running in {0} mode", DisplayProperties.CurrentOrientation.ToString()));
            EnsureAppActivated(args);
            HomePage.Current.ProcessSearchQuery(args.QueryText);
        }
    }
}
