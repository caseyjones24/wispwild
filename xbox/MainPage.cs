using System;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using Windows.Gaming.Input;
using Windows.Storage;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;

namespace Wispwild
{
    // The game itself comes from its website, so a new version needs no new install.
    // LB + RB + View held for a second swaps between the game and the check page. A tries again after an error.
    public sealed class MainPage : Page
    {
        const string Home = "https://caseyjones24.github.io/wispwild/";
        readonly WebView2 web = new WebView2 { DefaultBackgroundColor = Color.FromArgb(255, 11, 15, 26) };
        readonly TextBlock note = new TextBlock { Foreground = new SolidColorBrush(Color.FromArgb(255, 239, 230, 208)), FontSize = 34, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, MaxWidth = 1300 };
        readonly DispatcherTimer tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(8) };
        bool sendPad = true, onCheck, failed, starting, swapped;
        DateTime comboSince = DateTime.MaxValue;
        string lastPad = "";

        public MainPage()
        {
            var root = new Grid { Background = new SolidColorBrush(Color.FromArgb(255, 11, 15, 26)) };
            root.Children.Add(web); root.Children.Add(note); Content = root;
            Loaded += (s, e) => Start();
            tick.Tick += (s, e) => Tick(); tick.Start();
        }

        async void Start()
        {
            if (starting) return; starting = true; failed = false; note.Text = "";
            try
            {
                if (web.CoreWebView2 == null)
                {
                    await web.EnsureCoreWebView2Async();
                    var core = web.CoreWebView2;
                    core.Settings.AreDefaultContextMenusEnabled = false; core.Settings.IsStatusBarEnabled = false; core.Settings.IsZoomControlEnabled = false;
                    var js = await FileIO.ReadTextAsync(await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///page.js")));
                    await core.AddScriptToExecuteOnDocumentCreatedAsync(js);
                    core.WebMessageReceived += (s, a) => { if (a.TryGetWebMessageAsString() == "pad ok") sendPad = false; };
                    core.NavigationCompleted += (s, a) =>
                    {
                        if (a.IsSuccess) { note.Text = ""; web.Visibility = Visibility.Visible; web.Focus(FocusState.Programmatic); }
                        else Fail("The game could not be reached (" + a.WebErrorStatus + "). Check the internet connection.");
                    };
                    core.ProcessFailed += (s, a) => Fail("The game stopped (" + a.ProcessFailedKind + ").");
                }
                Go();
            }
            catch (Exception e) { Fail("The game could not start. " + e.GetType().Name + " 0x" + e.HResult.ToString("X8") + " " + e.Message); }
            starting = false;
        }

        void Go() { sendPad = true; lastPad = ""; web.CoreWebView2.Navigate(Home + (onCheck ? "check.html" : "")); }

        void Fail(string why) { failed = true; web.Visibility = Visibility.Collapsed; note.Text = why + "\n\nPress A to try again."; }

        void Tick()
        {
            var pad = Gamepad.Gamepads.FirstOrDefault(); if (pad == null) return;
            var r = pad.GetCurrentReading(); var b = r.Buttons;
            const GamepadButtons combo = GamepadButtons.LeftShoulder | GamepadButtons.RightShoulder | GamepadButtons.View;
            if ((b & combo) != combo) { comboSince = DateTime.MaxValue; swapped = false; }
            else if (comboSince == DateTime.MaxValue) comboSince = DateTime.UtcNow;
            else if (!swapped && DateTime.UtcNow - comboSince > TimeSpan.FromSeconds(1) && web.CoreWebView2 != null) { swapped = true; onCheck = !onCheck; Go(); }
            if (failed && (b & GamepadButtons.A) != 0) { Start(); return; }
            if (!sendPad || web.CoreWebView2 == null) return;
            // Only until the page sees the controller by itself.
            var s = new StringBuilder("{\"pad\":[");
            void N(double v) { s.Append(v.ToString("0.###", CultureInfo.InvariantCulture)).Append(','); }
            void B(GamepadButtons k) { N((b & k) != 0 ? 1 : 0); }
            N(r.LeftThumbstickX); N(-r.LeftThumbstickY); N(r.RightThumbstickX); N(-r.RightThumbstickY);
            B(GamepadButtons.A); B(GamepadButtons.B); B(GamepadButtons.X); B(GamepadButtons.Y); B(GamepadButtons.LeftShoulder); B(GamepadButtons.RightShoulder);
            N(r.LeftTrigger); N(r.RightTrigger); B(GamepadButtons.View); B(GamepadButtons.Menu); B(GamepadButtons.LeftThumbstick); B(GamepadButtons.RightThumbstick);
            B(GamepadButtons.DPadUp); B(GamepadButtons.DPadDown); B(GamepadButtons.DPadLeft); B(GamepadButtons.DPadRight);
            s.Length--; s.Append("]}"); var t = s.ToString();
            if (t != lastPad) { lastPad = t; web.CoreWebView2.PostWebMessageAsJson(t); }
        }
    }
}
