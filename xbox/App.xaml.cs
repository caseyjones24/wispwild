using System;
using Windows.ApplicationModel.Activation;
using Windows.UI.Core;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;

namespace Wispwild
{
    sealed partial class App : Application
    {
        public App()
        {
            // read once, when the browser part starts: sound may begin without a click
            Environment.SetEnvironmentVariable("WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS", "--autoplay-policy=no-user-gesture-required");
            Environment.SetEnvironmentVariable("WEBVIEW2_DEFAULT_BACKGROUND_COLOR", "FF0B0F1A");
            InitializeComponent();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs e)
        {
            ApplicationView.GetForCurrentView().SetDesiredBoundsMode(ApplicationViewBoundsMode.UseCoreWindow); // to the edges of the TV; the game keeps its own margin
            ApplicationViewScaling.TrySetDisableLayoutScaling(true); // 1920 x 1080 instead of 960 x 540
            SystemNavigationManager.GetForCurrentView().BackRequested += (s, a) => a.Handled = true; // B is the game's dodge
            if (Window.Current.Content == null) Window.Current.Content = new MainPage();
            Window.Current.Activate();
        }
    }
}
