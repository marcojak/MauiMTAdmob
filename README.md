
# MauiMTAdmob

#### Package name: Plugin.MauiMTAdmob
#### Latest version: 3.3.0 ([what's new](CHANGELOG.md)) - **[keeps your full-screen ads ready](#keep-an-ad-ready-330)**: they expire after an hour; from 3.2, [why an ad failed](#why-an-ad-failed-320), the same on Android and iOS; from 3.1, **cross-promotion with [BeeAppie](https://beeappie.com)**: the banners AdMob leaves empty now bring downloads to your apps ([see how](#turn-empty-ad-slots-into-downloads)); Android on the Google Mobile Ads Next-Gen SDK
#### 2.x line: 2.6.3 (legacy Google Mobile Ads SDK on Android), still maintained
#### Nuget link: https://www.nuget.org/packages/Plugin.MauiMTAdmob/
#### Guide: https://hightouchinnovation.com/MMTAdmobGuide
#### To buy the license visit https://hightouchinnovation.com/MMTAdmob


**The licensed version unlocks the mandatory Consent required by Google since the 16th of January. 
If you like, you can use the unlicensed version of the plugin and implement your choice of Certified CMP.
The license will help me to continue updating and supporting this plugin, adding all the newer features that Google implements.**

**App Open Ads and Native Ads are available only in the licensed version**
**The licensed version allows to preload multiple ads and show them when you prefer**


## Turn empty ad slots into downloads
Every banner AdMob can't fill is a spot in front of a real user, going to waste. With [BeeAppie](https://beeappie.com),
MTAdmob puts it to work: the empty slot promotes **your own apps**, and each tap opens your store page.

<img src="docs/beeappie-promo-in-empty-banner.gif" width="300" alt="The sample's BeeAppie promos page: the AdMob banner fails and a BeeAppie promo of another app takes its slot">

* **Grow your apps with the users you already have.** Launching a new app? Show it in all your others from day one, with no ad budget.
* **AdMob always comes first.** Promos only take the slots it leaves empty, so your ad revenue stays yours.
* **Two lines of code.** Every `MTAdView` in your app is covered, and your pages don't change.
* **Run it from the dashboard.** Launch, change or stop a promo in seconds, with no app update, and watch the views and taps come in.
* **Private by design.** Promos send no user, device or advertising ID, so they need no consent.

**[Create your free BeeAppie account](https://beeappie.com/?utm_source=mtadmob&utm_medium=readme)** and [set it up in three steps](#empty-banners-show-app-promos-with-beeappie-310). Start with one app for free; the Starter plan promotes up to three.

### One SDK for everything after launch
Cross-promotion is only the start. The same BeeAppie account gives your MAUI app:

* **Crash reports** with the steps that led to each crash, so you fix it before the bad reviews arrive
* **Push notifications**, sent by you or automatically, that bring users back
* **Support chat** inside your app, answered from your dashboard
* **Analytics** that show what people really use
* **Remote config and feature flags**, to change your app without a release
* **Leaderboards, achievements, polls and announcements**, with ready-made MAUI pages

One SDK, one dashboard, no server to build. Still sending crashes to App Center? It closes in March 2027:
[move to BeeAppie in a few lines](https://beeappie.com/guides/moving-from-app-center?utm_source=mtadmob&utm_medium=readme).

**[See BeeAppie for .NET MAUI](https://beeappie.com/for/maui?utm_source=mtadmob&utm_medium=readme)**

## Requirements
- .NET 10 (version 2.5.0 and later). If you are still on .NET 9, use version 2.4.0.
- iOS 15.4 or later.
- Android 7.0 (API 24) or later for version 3.x; Android 5.0 (API 21) or later for version 2.x.

## Version 3: Google Mobile Ads Next-Gen SDK
From version 3.0, Android runs on Google's [Google Mobile Ads Next-Gen SDK](https://developers.google.com/admob/android/next-gen),
which Google has made the preferred SDK for Android. iOS keeps using the Google Mobile Ads SDK 12.x,
because Google has not released a Next-Gen SDK for iOS.

**The public API is the same as in 2.x.** To update:
1. Update `Plugin.MauiMTAdmob` to 3.x.
2. Raise your Android `SupportedOSPlatformVersion` to `24.0` in your app's csproj.
3. Leave your code as it is.

Stay on 2.x if you need Android minSdk below 24, or if you mediate through a platform other than AdMob
(the Next-Gen SDK only supports AdMob mediation). 2.x keeps receiving fixes.

**Licence keys:** a "1 Major Version" licence is valid for the major version it was bought for. A key bought
for 2.x keeps working on every 2.x release but does not unlock the licensed features on 3.x: for those you
need a 3.x key. Perpetual ("Supporter") licences are valid for all versions, including 3.x.

Behaviour differences on Android in 3.x:
- `MTEventArgs.ErrorCode` keeps Google's numeric codes (from 3.2, prefer [`Reason`](#why-an-ad-failed-320)); `ErrorDomain` is now `com.google.android.libraries.ads.mobile.sdk`.
- Interstitials ignore the back key, as the Next-Gen SDK does.
- `AnchoredAdaptive` and `Smart` banners use Google's large anchored adaptive size.
- Ads loaded before the SDK has finished initialising are queued and loaded as soon as it is ready.

See the [changelog](CHANGELOG.md) for the full list.

## Sample
[MMTAdmobS10](MMTAdmobS10) is a complete .NET 10 sample app showing every ad type, consent and App Tracking Transparency.
Its license key only works with the sample's own application ID: replace it with yours.

### Test every ad format in one go
The sample has a self-test that loads and shows every ad format with Google's test ads, and writes the results to the
screen and the log (`[MTSelfTest] RESULT ...`). Start it with a launch option:

```sh
# Android (your package/activity: adb shell cmd package resolve-activity --brief com.hightouch.mmtadmobsample9)
adb shell am start -n <package>/<activity> --es selftest show
# iOS simulator
xcrun simctl launch --console-pty booted com.hightouch.mmtadmobsample9 --self-test=show
```

Options, separated by commas: `show` also shows the full-screen ads (close them yourself on Android), `reset` forgets the
saved consent so the consent form is shown again, `skipconsent` runs without the plugin's consent, and `banner` tests only
banners and the banner fallback (about 12 minutes). See [SelfTest.cs](MMTAdmobS10/SelfTest.cs).

### Try BeeAppie promos in the sample (optional)
Out of the box the sample is MTAdmob only. Give it your own BeeAppie key and it also gets a *BeeAppie promos* page:
a banner that never fills, so you can see a promo of your apps take its slot.

1. At [beeappie.com](https://beeappie.com), create an account and add two apps: one for the sample (it shows the
   promos) and the app you want to promote, with its store links. Under **Promos**, create a promo for the second
   app. It shows once BeeAppie has approved it.
2. Copy the **test key** (`bak_test_…`) of the sample's app from its page in the dashboard.
3. Create a file called `BeeAppie.local.props` in the `MMTAdmobS10` folder, next to `MMTAdmobS10.csproj`:

   ```xml
   <Project>
     <PropertyGroup>
       <BeeAppieAppKey>bak_test_your_key_here</BeeAppieAppKey>
     </PropertyGroup>
   </Project>
   ```

   The file is in `.gitignore`, so your key stays on your machine.
4. Build and run as usual (Visual Studio, Rider or `dotnet build`). If your IDE had the project open already, reload it.
   The first screen now has a **BeeAppie promos** button. To turn it off, delete the file and rebuild.

From the command line, `dotnet build -p:BeeAppieAppKey=bak_test_…` does the same without the file.

If you are looking for the Xamarin version of this plugin, you can visit: [MTAdmob](https://github.com/marcojak/MTAdmob)

## Current Status (Version 3.3.0)

|                       | **Android** | **iOS** | **Windows** | **Mac** |
|-----------------------|:-------------:|:---------:|:---------:|:---------:|
| Banner                |     :heavy_check_mark:     |   :heavy_check_mark:      |    :x:  |    :x:  |
| Collapsible Banner    |     :heavy_check_mark:     |   :heavy_check_mark:      |    :x:  |    :x:  |
| BeeAppie promos in empty banners (3.1) |     :heavy_check_mark:     |   :heavy_check_mark:      |    :x:  |    :x:  |
| Interstitial          |     :heavy_check_mark:     |  :heavy_check_mark:       |    :x:  |    :x:  |
| Rewarded              |    :heavy_check_mark:    |    :heavy_check_mark:     |    :x:  |    :x:  |
| Rewarded Interstitial |   :heavy_check_mark:    |    :heavy_check_mark:  |    :x:  |    :x:  |
| App Open Ads          |     :heavy_check_mark:     |   :heavy_check_mark:      |    :x:  |    :x:  |
| Native Ads            |     :heavy_check_mark:     |  :heavy_check_mark:      |    :x:  |    :x:  |


## Methods
|            **Consent**             |       **Banner**       | **Interstitial**     | **Rewarded**     | **Rewarded Interstitial**  | **App Open Ads**  |
|:----------------------------------:|:----------------------:|--------------------|----------------|--------------------------|--------------------------|
|    InitialiseAndShowConsentForm    |         LoadAd         |   LoadInterstitial   | LoadRewarded     | LoadRewardedInterstitial     | - |
| RequestTrackingAuthorizationAsync* |                        |   ShowInterstitial   | ShowRewarded     | ShowRewardedInterstitial     ||
|  GetTrackingAuthorizationStatus*   |                        | IsInterstitialLoaded | IsRewardedLoaded | IsRewardedInterstitialLoaded ||


## Events
| **Banner**      | **Interstitial**           | **Rewarded**         | **Rewarded Interstitial** | **App Open Ads** | **Native Ads** |
|-----------------|----------------------------|----------------------|---------------------------|------------------|------------------|
| AdsLoaded       | OnInterstitialLoaded       | OnRewardedLoaded     | OnRewardedLoaded          |OnAppOpenAdLoaded|OnNativeAdLoaded|
| AdsFailedToLoad | OnInterstitialFailedToLoad | OnRewardedFailedToLoad| OnRewardedFailedToLoad|OnAppOpenFailedToLoad|OnNativeFailedToLoad|
| AdsImpression   | OnInterstitialImpression   | OnRewardedImpression | OnRewardedImpression |OnAppOpenImpression|OnNativeImpression|
| AdsClicked      | OnInterstitialOpened	   | OnRewardedOpened	  | OnRewardedOpened	  |OnAppOpenOpened|OnNativeOpened|
| AdsOpened		  | OnInterstitialFailedToShow | OnRewardedFailedToShow| OnRewardedFailedToShow|OnAppOpenFailedToShow|OnNativeFailedToShow|
| AdsClosed       | OnInterstitialClosed	   | OnRewardedClosed	  | OnRewardedClosed	  |OnAppOpenClosed|OnNativeClosed|
| AdsSwiped 	  | OnInterstitialClicked*     | OnRewardedClicked*   | OnRewardedClicked*|OnAppOpenClicked|OnNativeClicked|
|  				  | 						   | OnUserEarnedReward   | OnUserEarnedReward||

*Only supported on iOS

## Keep an ad ready (3.3.0)
Google's interstitial, rewarded and rewarded interstitial ads can't be shown an hour after loading. Players of a long
session, or coming back to your app later, would find none. Ask the plugin to replace them in time:

```csharp
CrossMauiMTAdmob.Current.AutoRefreshExpiringAds = true;
```

* A loaded ad is replaced after 55 minutes, or on return to the app if it got old in the background. The old one stays
  available until its replacement arrives.
* If no replacement comes (offline, no fill), it is asked for again after 30 seconds, then longer, up to every 10 minutes.
  `IsInterstitialLoaded()`, `IsRewardedLoaded()` and the like are false once the old ad has expired.
* Only ads you loaded are replaced: load the first one, and the next after one is shown, as usual.
* `OnInterstitialLoaded` / `OnRewardedLoaded` are raised for a replacement only if the old ad had expired meanwhile.
* It is off by default because it makes ad requests of its own, about one an hour for each ad left unshown, which lowers
  the show rate in your AdMob reports a little.

## Why an ad failed (3.2.0)
Every failure event (`AdsFailedToLoad`, `OnInterstitialFailedToLoad`, `OnRewardedFailedToShow`, ...) says why in
`MTEventArgs.Reason`, with the same values on Android and iOS:

```csharp
CrossMauiMTAdmob.Current.OnInterstitialFailedToLoad += (sender, e) =>
{
    if (e.Reason == MTErrorReason.NoFill)
    {
        // No ad this time: try again later.
    }
};
```

| `Reason` | What it means |
|---|---|
| `NoFill` | Google had no ad this time. Normal now and then: try again later. If it always happens, check the ad unit id |
| `Network` | Google could not be reached: no connection, or a blocker |
| `Timeout` | Google took too long to answer |
| `InvalidRequest` | The request is wrong, usually the ad unit id |
| `InvalidAppId` | The AdMob app id is missing or wrong |
| `Internal` | An error inside Google's SDK or servers |
| `Mediation` | An error of a mediation network or its adapter |
| `AlreadyUsed` | The ad was already shown: load a new one |
| `NotReady` | The ad can't be shown yet, or doesn't fit the screen |
| `AppNotInForeground` | The ad can't be shown while the app is in the background (Android) |
| `Cancelled` | The request was cancelled (Android) |
| `ConsentNotGathered` | No ad was requested, because consent could not be gathered (banner fallback) |
| `ConsentFormUnavailable` | There is no consent form, or the message is not set up in AdMob (iOS) |
| `Unknown` | Anything else |
| `None` | No error |

`ErrorCode` still has Google's own number, which differs between Android and iOS (no fill is 3 on Android and 1 on
iOS), and `ErrorMessage` a technical text for your logs, not for your users. New reasons may be added later: treat the
ones you don't handle like `Unknown`.

## Empty banners: show app promos with BeeAppie (3.1.0)
From 3.1.0, when AdMob can't fill a banner (no fill, no network, a wrong ad unit), the slot shows an app promo from
[BeeAppie](https://beeappie.com) instead of staying empty. It works with the free and the licensed version of the plugin.

* **Your other apps** in every empty banner, linking to their store pages.
* **The promo network, if you join it:** show other developers' promos to earn credits, and your credits show your app in theirs. Works with a single app too.
* **Control from the dashboard**: choose which promos show, leave some out or turn them off, with no app update.
* **Views and taps counted** for each promo.
* **Clearly labelled**: "Also by us" for your apps, "Sponsored" for network promos, at the slot's height, never styled like a Google ad.

Set it up:
1. Create an account at [beeappie.com](https://beeappie.com), add your apps and copy the app key of the app with the banners.
2. Add the NuGet package [BeeAppie.Maui.MTAdmob](https://www.nuget.org/packages/BeeAppie.Maui.MTAdmob).
3. In `MauiProgram.cs`, after `UseMauiMTAdmob`:

```csharp
builder
    .UseMauiApp<App>()
    .UseMauiMTAdmob()
    .UseBeeAppie("your-app-key")
    .UseBeeAppiePromos();
```

That's all: every `MTAdView` now falls back to BeeAppie, and your pages don't change. `UseFallback="False"` keeps
one banner AdMob only. Use the test key (`bak_test_…`) in debug builds: test promotions are marked "Test" and
don't count. Full guide: [BeeAppie.Maui.MTAdmob](https://www.nuget.org/packages/BeeAppie.Maui.MTAdmob#readme-body-tab). Read more: [Empty AdMob banners in .NET MAUI? Fill them with app promos instead](https://www.hightouchinnovation.com/blog/maui-empty-admob-banners).

How it works: the AdMob view is destroyed while the promotion shows (nothing is requested out of sight), the
slot keeps a fixed height, and a fresh AdMob view is tried after 60 s, then 2 and 5 min, only while the banner
is on screen and the app is in the foreground. AdMob ads always come first. From 3.1.1 promos also fill the
slot when consent couldn't be gathered (licensed version), for example when an ad blocker stops Google's consent server.

**Full-screen promos too.** When no interstitial is ready, show a promo at the same natural break:

```csharp
if (CrossMauiMTAdmob.Current.IsInterstitialLoaded())
    CrossMauiMTAdmob.Current.ShowInterstitial();
else
    await BeeAppieUI.ShowFullscreenPromoAsync();
```

The sample app shows it: build it with your BeeAppie test key (see [Sample](#sample)).

### Alternative: your own fallback view
If you'd rather draw the empty slot yourself, for example a "Go Pro" banner, implement `IMTBannerFallback`
(BeeAppie uses this same hook, with the same rules):

```csharp
CrossMauiMTAdmob.Current.BannerFallback = new MyFallback(); // implements IMTBannerFallback
```

Full guide: [Banner fallback](https://hightouchinnovation.com/MMTAdmobGuide).

Also in 3.1: `AdSize` defaults to `AnchoredAdaptive` on both platforms (set `AdSize="Banner"` for the old
Android 320x50), hidden banners load only once visible, and debug mode logs each banner request.

## Ad revenue, Ad Inspector, privacy and targeting (3.0.0)
- `OnAdPaid`: impression-level ad revenue for every format (format, ad unit, value, currency, precision, ad source).
- `OpenAdInspector()` and `OnAdInspectorClosed`: open Google's Ad Inspector on a test device.
- `PublisherPrivacyPersonalizationState`: Google's publisher privacy treatment.
- `ContentUrl` and `NeighboringContentUrls`: content mapping sent with every request.
- `CustomTargeting`: key-value targeting sent with every request (Google Ad Manager).

## Native ads
Give the `MTMediaView` in your native ad template at least 120x120: Google requires it for video ads, and the
native ad validator flags anything smaller. In a `Grid` template, avoid `*` rows around the media view, as they
can shrink it below its requested size. The templates in the sample show working layouts.


## Important for iOS

Add your AdMob app ID to your Info.plist:

```xml
<key>GADApplicationIdentifier</key>
<string>YOUR APPLICATION ID</string>
```

To show the App Tracking Transparency dialog (the plugin asks for it after the consent form), also add:

```xml
<key>NSUserTrackingUsageDescription</key>
<string>This identifier will be used to deliver personalized ads to you.</string>
```

Without this key iOS never shows the dialog and tracking is always denied.

### Consent form not showing?
Turn on debug mode (`debugMode: true` in `Init`, or `CrossMauiMTAdmob.Current.DebugMode = true`). The plugin then logs each step of the consent flow, prefixed with `[MauiMTAdmob]`, so you can tell a form that was not required from one that failed.

With `SkipConsent = true` and `initialiseConsentAtStartup: false`, ads don't start until your app calls
`CrossMauiMTAdmob.Current.InitialiseConsent()` (after your own consent flow); in debug mode the plugin says so.

### Testing on Windows

As the package Xamarin.Google.Mobile.iOS.MobileAds doesn't work on Windows, you need a MAC to test this library.
If you connect your iOS device directly to Windows and run it, the library will not work.
Unfortunately, this issue doesn't depend on this library so I cannot solve this.

If you get an error saying that the compiler cannot find the Init method, just update your MAUI workload to the latest version.
After that, everything will work correctly.


### FOR MAC USERS WITH Mx PROCESSORS

If you compile the app on a Mac with Mx processors, you could get an error about architecture,
to fix it, add to your csproj file these lines:

    <PropertyGroup Condition="$(TargetFramework.Contains('-ios'))">
        <RuntimeIdentifier>iossimulator-x64</RuntimeIdentifier>
    </PropertyGroup>

    <PropertyGroup>
        <ForceSimulatorX64ArchitectureInIDE>true</ForceSimulatorX64ArchitectureInIDE>
    </PropertyGroup>
