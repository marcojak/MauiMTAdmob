using Plugin.MauiMtAdmob;
using Plugin.MauiMtAdmob.Controls;
using Plugin.MauiMtAdmob.Extra;
using Plugin.MauiMtAdmob.Interfaces;

namespace MMTAdmobSample10;

/// <summary>
/// Tries the banner fallback: a banner with an ad unit that never fills, so the fallback shows; after 60 s (then
/// 2 and 5 min) the plugin tries AdMob again in the visible slot.
/// </summary>
public class BannerFallbackPage : ContentPage
{
    private readonly Label _log = new() { FontSize = 12 };
    private readonly MTAdView _banner;
    private IMTBannerFallback? _previousFallback;

    public BannerFallbackPage()
    {
        Title = "Banner fallback";

        // An ad unit id that doesn't exist: every request fails, like a no-fill.
        _banner = new MTAdView { AdsId = "ca-app-pub-3940256099942544/0000000000" };
        _banner.AdsLoaded += (_, _) => Log("AdsLoaded");
        _banner.AdsFailedToLoad += (_, e) => Log($"AdsFailedToLoad {e.Reason} ({e.ErrorCode}): {e.ErrorMessage}");
        _banner.AdsImpression += (_, _) => Log("AdsImpression");
        _banner.AdsClicked += (_, _) => Log("AdsClicked");

        var useTestUnit = new Button { Text = "Use Google's test banner (fills)" };
        useTestUnit.Clicked += (_, _) =>
        {
            _banner.AdsId = DeviceInfo.Platform == DevicePlatform.Android ? "ca-app-pub-3940256099942544/6300978111" : "ca-app-pub-3940256099942544/2934735716";
            Log("Ad unit set to Google's test banner; it is used from the next AdMob try");
        };

        var toggle = new Button { Text = "Hide / show banner" };
        toggle.Clicked += (_, _) =>
        {
            _banner.IsVisible = !_banner.IsVisible;
            Log($"IsVisible = {_banner.IsVisible}");
        };

        var intro = new Label
        {
            Text = "This banner's ad unit never fills, so the fallback below shows instead.",
            FontAttributes = FontAttributes.Bold
        };

        Content = new Grid
        {
            RowDefinitions = [new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)],
            Children =
            {
                new ScrollView
                {
                    Content = new VerticalStackLayout
                    {
                        Padding = 20,
                        Spacing = 12,
                        Children = { intro, useTestUnit, toggle, _log }
                    }
                },
            }
        };

        ((Grid)Content).Add(_banner, 0, 1);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _previousFallback = CrossMauiMTAdmob.Current.BannerFallback;
        CrossMauiMTAdmob.Current.BannerFallback = new SampleFallback(Log);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        CrossMauiMTAdmob.Current.BannerFallback = _previousFallback;
    }

    private void Log(string text)
    {
        Console.WriteLine($"[BannerFallbackPage] {text}");
        MainThread.BeginInvokeOnMainThread(() => _log.Text = $"{DateTime.Now:HH:mm:ss} {text}\n{_log.Text}");
    }

    private sealed class SampleFallback(Action<string> log) : IMTBannerFallback
    {
        public Task<View?> CreateViewAsync(MTBannerFallbackRequest request, CancellationToken cancellationToken)
        {
            log($"Fallback asked for {request.Width:0}×{request.Height:0}");
            View view = new Border
            {
                BackgroundColor = Colors.DarkSlateBlue,
                StrokeThickness = 0,
                Content = new Label
                {
                    Text = $"Also by us · shown at {DateTime.Now:HH:mm:ss}",
                    TextColor = Colors.White,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                }
            };
            return Task.FromResult<View?>(view);
        }

        public void OnViewRemoved(View view) => log("Fallback removed (AdMob try)");
    }
}
