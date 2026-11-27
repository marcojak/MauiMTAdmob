using BeeAppie.Maui;
using Plugin.MauiMtAdmob;
using Plugin.MauiMtAdmob.Controls;

namespace MMTAdmobSample10;

/// <summary>
/// BeeAppie promos where AdMob has nothing to show. The banner's ad unit never fills, so MTAdmob shows one of your BeeAppie
/// promos in its slot (UseBeeAppiePromos() in MauiProgram) and tries AdMob again after 60 s, then 2 and 5 minutes.
/// The interstitial button shows a full-screen BeeAppie promo when no interstitial is loaded.
/// </summary>
public class BeeAppiePromosPage : ContentPage
{
    private static readonly string InterstitialId = "ca-app-pub-3940256099942544/1033173712";
    private readonly Label _log = new() { FontSize = 12 };

    public BeeAppiePromosPage()
    {
        Title = "BeeAppie promos";

        // An ad unit that doesn't exist: every request fails, like a no-fill.
        var banner = new MTAdView { AdsId = "ca-app-pub-3940256099942544/0000000000" };
        banner.AdsLoaded += (_, _) => Log("AdMob: banner loaded");
        banner.AdsFailedToLoad += (_, e) => Log($"AdMob: no banner ({e.ErrorCode}), a BeeAppie promo takes the slot");

        var useTestUnit = new Button { Text = "Use Google's test banner (fills)" };
        useTestUnit.Clicked += (_, _) =>
        {
            banner.AdsId = DeviceInfo.Platform == DevicePlatform.Android ? "ca-app-pub-3940256099942544/6300978111" : "ca-app-pub-3940256099942544/2934735716";
            Log("Google's test banner is used from the next AdMob try");
        };

        var loadInterstitial = new Button { Text = "Load an interstitial" };
        loadInterstitial.Clicked += (_, _) =>
        {
            CrossMauiMTAdmob.Current.LoadInterstitial(InterstitialId);
            Log("Loading an interstitial");
        };

        var showInterstitial = new Button { Text = "Show the interstitial, or a promo" };
        showInterstitial.Clicked += async (_, _) =>
        {
            if (CrossMauiMTAdmob.Current.IsInterstitialLoaded())
            {
                CrossMauiMTAdmob.Current.ShowInterstitial();
                Log("AdMob interstitial shown");
            }
            else
                Log(await BeeAppieUI.ShowFullscreenPromoAsync() ? "No interstitial loaded: BeeAppie promo shown" : "No interstitial and no promo");
        };

        var intro = new Label
        {
            Text = "This banner's ad unit never fills, so one of your BeeAppie promos shows in its slot instead. " +
                   "Which promos show is set in your BeeAppie dashboard (Promos).",
        };

        var grid = new Grid
        {
            RowDefinitions = [new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)],
        };
        grid.Add(new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 20,
                Spacing = 12,
                Children = { intro, useTestUnit, loadInterstitial, showInterstitial, _log }
            }
        });
        grid.Add(banner, 0, 1);
        Content = grid;
    }

    private void Log(string text)
    {
        Console.WriteLine($"[MTAdmobSample] {text}");
        MainThread.BeginInvokeOnMainThread(() => _log.Text = $"{DateTime.Now:HH:mm:ss} {text}\n{_log.Text}");
    }
}
