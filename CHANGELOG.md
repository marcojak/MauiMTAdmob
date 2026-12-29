# Changelog

Release notes for [Plugin.MauiMTAdmob](https://www.nuget.org/packages/Plugin.MauiMTAdmob/).

## 3.3.0

- New (Android and iOS, free and licensed versions): `AutoRefreshExpiringAds` keeps an interstitial, rewarded or rewarded interstitial ad ready (Ad Manager ones too). Google's ads can't be shown an hour after loading: with `CrossMauiMTAdmob.Current.AutoRefreshExpiringAds = true`, a loaded ad is replaced after 55 minutes, or on return to the app if it got old in the background. The old ad stays available until its replacement arrives; if none does, it is asked for again after 30 s, then longer, up to every 10 minutes. No requests in the background. The loaded event is raised only if the old ad had expired meanwhile. Off by default, as it makes ad requests of its own.
- Fixed: an interstitial, rewarded or rewarded interstitial ad loaded over an hour ago (too old to show) still counted as loaded. An app that only loads an ad when none is loaded kept it, and it then failed to show. `IsInterstitialLoaded()`, `IsRewardedLoaded()` and the like, and the numbers of loaded ads, now leave out expired ads.
- Fixed (Android, licensed version): `Reset()` did nothing when called before consent had been requested, for example with `initialiseConsentAtStartup: false`. It now clears the consent saved by earlier launches, so the form is shown again. `Reset()` is for testing only.

## 3.2.0

- New (Android and iOS): `MTEventArgs.Reason` says why an ad or the consent form failed, with the same values on both platforms: `NoFill`, `Network`, `Timeout`, `InvalidRequest`, `InvalidAppId`, `Internal`, `Mediation`, `AlreadyUsed`, `NotReady`, `AppNotInForeground`, `Cancelled`, `ConsentNotGathered`, `ConsentFormUnavailable`, `Unknown`, or `None` without an error. `ErrorCode`, `ErrorMessage` and `ErrorDomain` are still there. The banner fallback gets it too (`MTBannerFallbackRequest.Error.Reason`).
- Fixed (Android): the consent failure events have an `ErrorCode` (it was always null).
- Changed (iOS): `ErrorMessage` is the short text in every event (some had Google's long technical one). Debug mode prints the long one.
- Android: Google Mobile Ads Next-Gen SDK 1.5.0 (`Xamarin.Google.Android.Libraries.Ads.Mobile.Sdk` 1.5.0.1). If your app references `Xamarin.AndroidX.Fragment.Ktx` itself, use 1.9.1 or later.
- Fixed (iOS): a failed interstitial, rewarded or rewarded interstitial load is always reported. It was not when another ad had filled the cache meanwhile, or, for rewarded formats, when Google gave neither an ad nor an error.
- Fixed (iOS): when Google gives no error, `ErrorCode` is -1 ("Unknown error"), as on Android. It was 0, which on iOS means "invalid request".

## 3.1.1

- Fixed (Android and iOS, licensed version): the banner fallback, and so BeeAppie promos, now also shows when consent could not be gathered, for example when the network or an ad blocker (Pi-hole) stops Google's consent server on a first launch. Google's consent SDK then says ads can't be requested, so no AdMob request was made, the banner never failed and the slot stayed empty. No AdMob request is made in this case either: the fallback's `MTBannerFallbackRequest.Error` has the domain `MTAdmob.Consent`. Retries keep the fallback while consent is missing; once consent is set up (next launch, or `InitialiseConsent()`), AdMob is tried straight away.
- New (debug mode): the console says when the banner fallback is asked (with the reason), when it returns no view, and when none is set or `UseFallback` is off.

## 3.1.0

Self-promotion in empty banners, and support for BeeAppie promotions.

- New: banner fallback. When AdMob can't fill a banner, show your own view in the slot instead of leaving it blank: a promotion of your other apps, a "Go Pro" offer, or anything you build.
- New: support for [BeeAppie](https://beeappie.com) promotions. With the `BeeAppie.Maui.MTAdmob` package and one line in `MauiProgram.cs`, empty banners show promotions of your apps that you manage from the BeeAppie dashboard. Guide: [Promos in empty AdMob banners](https://beeappie.com/docs/admob).
- New: `CrossMauiMTAdmob.Current.BannerFallback` takes an `IMTBannerFallback` (free and licensed versions). When a banner fails before it has shown an ad, the AdMob view is destroyed and your view shows in the same slot at a fixed height; after 60 s (then 2 and 5 min) a fresh AdMob view is tried in the visible slot. No retries while the app is in the background or the banner is off screen. AdMob and the fallback are never shown together.
- New: `MTAdView.UseFallback` (default `true`) turns the fallback off for one banner.
- Changed: `MTAdView.AdSize` now defaults to `AnchoredAdaptive` (full width) on both platforms. Android used to default to a fixed 320x50; set `AdSize="Banner"` to keep that. Android uses Google's large anchored adaptive size, iOS the standard one, so the heights differ.
- Changed: the banner's native view is now a container holding Google's `AdView` / `GADBannerView`. Code that cast the handler's `PlatformView` to `AdView` or `GADBannerView` needs updating; nothing else changes without a fallback.
- Fixed (Android and iOS): banners hidden with `IsVisible = false` no longer load automatically (on start, SDK ready or consent); they load when they become visible. Requesting ads nobody can see is against AdMob's rules.
- Fixed (iOS): `MTAdView.AdSize` was ignored (always anchored adaptive); fixed sizes (`Banner`, `LargeBanner`, `MediumRectangle`, `FullBanner`, `Leaderboard`) and `InlineAdaptive` now apply.
- Fixed (iOS): a banner shown after being hidden no longer fails with "Invalid ad width or height." (code 0).
- Fixed (Android): a banner that loads into a slot already on screen could lose its `AdsImpression` and `OnAdPaid` events (the SDK reported them before the plugin had set the ad's callbacks).
- Fixed (Android and iOS): a banner whose load or consent callback arrived after its page closed no longer crashes ("VirtualView cannot be null here").
- Fixed (Android and iOS): an ad narrower than its slot (e.g. 320x50 on a tablet) is centred instead of sitting at the left.
- New (debug mode): the console says when ads are not started because `SkipConsent` is on and `initialiseConsentAtStartup` is off (ads then start when the app calls `InitialiseConsent()`), and logs each banner request (`[MauiMTAdmob] Banner request: <ad unit>`); on Android also each banner impression and click the SDK reports.

## 2.6.3

- Fixed: an interstitial, rewarded or rewarded interstitial ad loaded over an hour ago (too old to show) still counted as loaded. An app that only loads an ad when none is loaded kept it, and it then failed to show. `IsInterstitialLoaded()`, `IsRewardedLoaded()` and the like, and the numbers of loaded ads, now leave out expired ads.
- Fixed (Android, licensed version): `Reset()` did nothing when called before consent had been requested, for example with `initialiseConsentAtStartup: false`. It now clears the consent saved by earlier launches, so the form is shown again. `Reset()` is for testing only.

## 2.6.2

- Changed (iOS): `ErrorMessage` is the short text in every event (some had Google's long technical one). Debug mode prints the long one.
- Fixed (iOS): a failed interstitial, rewarded or rewarded interstitial load is always reported. It was not when another ad had filled the cache meanwhile, or, for rewarded formats, when Google gave neither an ad nor an error.
- Fixed (iOS): when Google gives no error, `ErrorCode` is -1 ("Unknown error"), as on Android. It was 0, which on iOS means "invalid request".

## 2.6.1

- Fixed (Android and iOS): banners hidden with `IsVisible = false` no longer load automatically (on start, SDK ready or consent); they load when they become visible. Requesting ads nobody can see is against AdMob's rules.
- Fixed (iOS): a banner shown after being hidden no longer fails with "Invalid ad width or height." (code 0).
- New (debug mode): the console says when ads are not started because `SkipConsent` is on and `initialiseConsentAtStartup` is off (ads then start when the app calls `InitialiseConsent()`).
- The banner fallback of 3.1.0 is not part of 2.x.

## 3.0.0

Android moves to Google's [Mobile Ads Next-Gen SDK](https://developers.google.com/admob/android/next-gen). The public API is unchanged: update the package, raise your Android `SupportedOSPlatformVersion` to `24.0`, and keep your code as it is. The 2.x line, on the legacy SDK, is still maintained for apps that cannot move yet.

- Android: Google Mobile Ads Next-Gen SDK 1.4.0, through Microsoft's binding `Xamarin.Google.Android.Libraries.Ads.Mobile.Sdk`, replaces `Xamarin.GooglePlayServices.Ads.Lite`.
- Android minSdk is now 24 (was 21), as the Next-Gen SDK requires.
- iOS is unchanged: Google Mobile Ads SDK 12.12.0. Google has not released a Next-Gen SDK for iOS.
- New (Android and iOS): `OnAdPaid` (impression-level ad revenue for every format), `OpenAdInspector()` and `OnAdInspectorClosed`, `PublisherPrivacyPersonalizationState`, `ContentUrl` / `NeighboringContentUrls` and `CustomTargeting`.
- Fixed (Android): native ads now resize to their template, so assets no longer spill outside the native ad view (the native ad validator reported "assets outside native ad view" and "MediaView too small").
- Android: `Load*`, `SetAppMuted`, `SetAppVolume` and `OpenAdInspector` called before the SDK has finished initialising are queued instead of failing.
- Android: the request configuration (test devices, content rating, child-directed / under-age tags) applies from the first request. The child-directed and under-age tags are mapped to the Next-Gen age treatment as Google documents.
- Android: `ErrorCode` keeps Google's numeric codes (3 = no fill, ...); `ErrorDomain` is now `com.google.android.libraries.ads.mobile.sdk`.
- Android banners: destroyed when removed, as Google requires; refreshes raise `AdsLoaded` and update the height; `AnchoredAdaptive` and `Smart` use Google's large anchored adaptive size.
- Android native ads are destroyed when replaced or when their view is removed.
- Android interstitials ignore the back key (Next-Gen SDK behaviour).
- Only AdMob mediation is supported on Android. Stay on 2.x if you mediate through another platform or need minSdk below 24.
- Licensing: a "1 Major Version" licence key bought for 2.x does not unlock the licensed features on 3.x; you need a 3.x key. Perpetual ("Supporter") licences are valid for all versions.

## 2.6.0

Release of the 2.x line, which keeps Android on the legacy Google Mobile Ads SDK (minSdk 21). Version 3.x moves Android to the Next-Gen SDK with the same API.

- New (Android and iOS): `OnAdPaid`, impression-level ad revenue for banners, interstitials, rewarded, rewarded interstitial, app open and native ads (format, ad unit, value, currency, precision, ad source, response id).
- New: `OpenAdInspector()` and `OnAdInspectorClosed`, to open Google's Ad Inspector and debug requests and mediation.
- New: `PublisherPrivacyPersonalizationState` (Google's publisher privacy treatment), `ContentUrl` and `NeighboringContentUrls` (content mapping) and `CustomTargeting` (key-value targeting for Google Ad Manager).
- Fixed (Android): native ads now resize to their template, so assets no longer spill outside the native ad view (the native ad validator reported "assets outside native ad view" and "MediaView too small").
- Fixed (iOS): App Open Ads now load when `SkipConsent` is set.
- The XML documentation is now named after the assembly, so IntelliSense shows it.
- Licensing: a "1 Major Version" licence key is valid only for the major version it was issued for, without the previous one-year grace for keys from an earlier major version. 2.x keys keep working on 2.6.0; perpetual licences are valid for all versions.

## 2.5.1

iOS consent and App Tracking Transparency fixes (licensed version):

- Fixed the consent form never appearing, and ads never starting, when consent was requested at launch before the app window existed. The plugin now waits up to 5 seconds for the window; if there is still none, ads start anyway when consent allows it.
- The App Tracking Transparency dialog is now requested only once the app is active, because iOS silently ignores earlier requests. If iOS still skips it, it is asked again the next time the app becomes active; ads do not wait for it.
- If NSUserTrackingUsageDescription is missing from Info.plist, the plugin now logs it instead of failing silently (without it iOS never shows the tracking dialog).
- With DebugMode enabled, each step of the consent flow is logged (consent status, form status, whether ads can be requested).

## 2.5.0

- Removed support for .NET 9: the package now targets .NET 10 only
- Fixed OnNativeAdLoaded being raised before the ad was available
- Native ads older than one hour are discarded before showing, as required by Google
- ShowInterstitial, ShowRewarded, ShowRewardInterstitial and the Ad Manager Show methods can now be called from a background thread
- iOS: an ad that can no longer be presented now raises OnInterstitialFailedToShow / OnRewardedFailedToShow and is removed from the queue
- Fixed banner handlers never being released (memory leak) and banners now release their native view when removed
- Android: the Load methods (interstitial, rewarded, rewarded interstitial, Ad Manager, native) can now be called from a background thread instead of throwing "Must be called on the main UI thread"
- Android: Ad Manager banners now use the control's BannerMode instead of always the global DefaultBannerMode
- Android: Init can be called again when MainActivity is recreated; the plugin follows the new activity instead of starting over
- Android: OnResume no longer throws when called before Init

## 2.4.0

- Added Google Ads Manager implementation on iOS
- Updated Xamarin.GooglePlayServices.Ads.Lite to version 124.0.0.4 (Android)
- Updated Xamarin.Google.UserMessagingPlatform to version 4.0.0.2 (Android)

## 2.3.1

- Added possibility to manually call the iOS tracking authorization request (licensed version only).
- Added GetTrackingAuthorizationStatus() method to get ATT status on iOS
- Fixed GetSdkVersion() method to properly format GADVersionNumber on iOS
- Fixed SetAppMuted() and SetAppVolume() methods for iOS

## 2.3.0

- Added support for .NET 10
- Fixed an issue preventing to disable the automatic plugin initialization on iOS
- Minor improvements

## 2.2.0

- Updated native iOS bindings to version 12.12 to fix crashes on iOS
- Fixed an issue with Rewarded Interstitial on iOS that was preventing to receiving the UserEarnedReward event

## 2.1.0

- Renamed MauiMTAdmob to MauiMtAdmob (BREAKING CHANGE)
- Added support for Native Ads on iOS
- Added ATTrackingManager request (licensed version) - Remember to add `NSUserTrackingUsageDescription` to your Info.plist
- Updated to support new version of MTAdmob.iOS.Binding (12.9.0)
- Updated to support new version of MTAdmob.UMP.iOS.Binding (3.0.0)
- Added support for new version of Xamarin.GooglePlayServices.Ads.Lite (124.0.0.3)
- Added support for new version of Xamarin.Google.UserMessagingPlatform (3.2.0.3)
- Removed support for .Net8

## 2.0.2

- Updated to support new version of MTAdmob.iOS.Binding (11.2.0.3) to reduce the length of the binding path that was causing compilation issues on iOS
- Updated to support new version of MTAdmob.UMP.iOS.Binding (2.7.0.2) to reduce the length of the binding path that was causing compilation issues on iOS
- Breaking changes: Now the Init and InitialiseConsent methods on iOS accepts an array of strings for test devices rather than a single test device ID.

## 2.0.1

- Updated Xamarin.GooglePlayServices.Ads.Lite to version 124.0.0.1
- Updated Xamarin.Google.UserMessagingPlatform to version 3.2.0.1
- Fixed crash happening on iOS with Rewarded ads

## 2.0.0

- This version now uses a new custom binding library for iOS
- Added DebugMode property to show/hide logs during development. The property is set to false by default. You can change it in the Init method.
- Removed Obsolete from UserPersonalizedAds property
- Added the banner AdSwipeGestureClicked event on Android
- Removed the banner AdLeftApplication event on Android
- Removed OnRewardedVideoAdCompleted event on iOS
- Renamed property AdsId to BannerAdsId
- Updated DebugGeography enum
- Refactored most of the code to improve performance and stability

## 1.7.2

- Updated Xamarin.GooglePlayServices.Ads to version 123.6.0 (Android)

## 1.7.1

- Added .Net8 and .Net9 as TargetFrameworks

## 1.7.0

- Added support for .NET 9
- Updated Xamarin.GooglePlayServices.Ads.Lite to version 123.4.0 (Android)
- Added support for Ad Manager: Banner, Native, Interstitial, Rewarded, Rewarded interstitial (Android, licensed version)
- Added UseAdManagerForNativeAds property to use Ad Manager for Native Ads
- Use SkipConsent as workaround to solve issue with UMP and .Net9
- Minor improvements

## 1.6.4

- Minor improvements
- Updated Xamarin.GooglePlayServices.Ads.Lite to version 123.1.0.1 (Android)
- Updated Xamarin.Google.UserMessagingPlatform to version 3.0.0.1 (Android)

## 1.6.3

- AdLoaded and AdFailedToLoad events are now properly registered on iOS

## 1.6.2

- Fixed Server Side Verification on both Android and iOS

## 1.6.1

- Updated Xamarin.GooglePlayServices.Ads.Lite to version 123.1.0 (Android)
- Fixed bug on iOS

## 1.6.0

- Updated Xamarin.GooglePlayServices.Ads.Lite to version 123.0.0 (Android)

## 1.5.1

- Added property SkipConsent to skip the consent form. (Set it before Initialising the plugin)

## 1.5.0

- Fixed issue preventing consent form to be shown on iOS in some cases
- Fixed a possible crash on iOS when registering the events
- Improved code for both Android and iOS

## 1.4.5

- Added support for new MAUI Multi project format
- Minor improvements

## 1.4.4

- Added back support for Windows projects

## 1.4.3

- Added collapsible banners for Android (licensed version)
- Added possibility to manually load the consent form (licensed version)
- Minor code improvements
- Updated Xamarin.GooglePlayServices.Ads.Lite to version="122.3.0.3" (Android)
- Updated Xamarin.Google.UserMessagingPlatform to version="2.1.0.3" (Android)

## 1.4.2

- Fixed an issue on iOS that caused the plugin to crash when it's not possible to complete an Ad Request

## 1.4.1

- Minor update

## 1.4.0

- The licensed version now allows to load and cache multiple ads and show them as needed.
- Several new methods have been added to the plugin to allow you to manage the ads in a more flexible way.

## 1.3.3

- Fixed bug on iOS where Rewarded ads were loaded only once

## 1.3.2

- Fixed possible crash when Loading a banner

## 1.3.1

- Improved automatic loading of banners

## 1.3.0

- Added PREVIEW support for Native Ads on Android (iOS will be added soon) (LICENSED VERSION ONLY)
- Added automatic loading of banners
- Added properties IsPluginInitialised and IsMobileAdsReady
- Minor code improvements

## 1.2.1

- Added support for .Net7
- Added event OnMobileAdsInitialized

## 1.2.0

- Added support for Open Ads on both Android and iOS

## 1.1.3

- Fixed crash that might happen on iOS simulator

## 1.1.2

- Fixed issue with ARM64

## 1.1.1

- Fixed issue with Xamarin.Build.Download
- Replaced problematic iOS.UserMessagingPlatform with custom one

## 1.1.0

- Support for .Net8
- Added UMP support for mandatory consent for EU users (available only in the licensed version)
- Updated Xamarin.GooglePlayServices.Ads.Lite to 122.3.0.2

## 1.0.4

- Added support for .Net6

## 1.0.3

- Solved crash showing banners on iOS
- Updated Xamarin.GooglePlayServices.Ads.Lite to 121.4.0

## 1.0.2

- Fixed issue with interstitials on iOS
- Added code to avoid compatibility problems with Windows (this platforms is still not supported as Admob is not available here.)

## 1.0.1

- Added user-messaging-platform-2.0.0 for Android

## 1.0.0

- First version supporting MAUI
