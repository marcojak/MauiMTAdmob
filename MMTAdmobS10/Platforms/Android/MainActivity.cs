using Android.App;
using Android.Content.PM;
using Android.OS;
using Plugin.MauiMtAdmob;

namespace MMTAdmobSample10;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle savedInstanceState)
    {
        // Unattended run of every ad format; see SelfTest.cs. It must run before base.OnCreate,
        // which creates the MAUI window and so decides which page is shown.
        SelfTest.Configure(null, Intent?.GetStringExtra("selftest"));

        base.OnCreate(savedInstanceState);

        string appId = "ca-app-pub-3940256099942544~3347511713";

        string license = "ZIrXQSue3vFYNfMSzKXkStXSLUgy6vEfkwHfvSnCkx1Vk+FwzixDZaE4UnYdcD6h+tqWdo1LWRxQ+E3Z6eYhwjAb4JLnSeDNL+M="; //<-- Your license key here
        string deviceId = ""; //<--- Your test device id here
        string OPENADS_AD_UNIT_ID = "ca-app-pub-3940256099942544/9257395921";
        string NATIVEADS_AD_UNIT_ID = "ca-app-pub-3940256099942544/2247696110";
        bool enableOpenAds = false;
        bool initialiseConsentAtStartup = true;
        if (SelfTest.IsEnabled)
            enableOpenAds = true; // so the app-open step has something to test

        // Self-test option "reset": forget the saved consent before Init asks for it, so the form is shown again.
        if (SelfTest.ResetConsent)
            Xamarin.Google.UserMesssagingPlatform.UserMessagingPlatform.GetConsentInformation(this)?.Reset();

        //If you have a license code:
            
        //CrossMauiMTAdmob.Current.SkipConsent = true;
            
        CrossMauiMTAdmob.Current.Init(this, appId, license, NATIVEADS_AD_UNIT_ID,OPENADS_AD_UNIT_ID, enableOpenAds, false, deviceId, true, Plugin.MauiMtAdmob.Extra.DebugGeography.DEBUG_GEOGRAPHY_EEA, initialiseConsentAtStartup, true);
        //If you don't have a license code, you can use the following line instead:
        //CrossMauiMTAdmob.Current.Init(this, appId);
    }

    // Add the following code to the MainActivity class to handle the lifecycle events:
    // CrossMauiMTAdmob.Current.OnResume() allows to load and show the app open ad when the app is resumed.
    // You need to add your logic to decide if and when show the app open ad.
    // You can use CrossMauiMTAdmob.Current.AreOpenAdsEnabled to enable or disable the app open ads.
    protected override void OnResume()
    {
        base.OnResume();
        CrossMauiMTAdmob.Current.OnResume();
    }
}