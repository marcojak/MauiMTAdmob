using System.Diagnostics;
using Plugin.MauiMtAdmob;
using Plugin.MauiMtAdmob.Controls;
using Plugin.MauiMtAdmob.Extra;
using Plugin.MauiMtAdmob.Interfaces;

namespace MMTAdmobSample10;

/// <summary>
/// Unattended banner run for real devices (self-test option "banner", see <see cref="SelfTest"/>), using Google's test
/// ad units only. First the banner without a fallback (what existing users get), then the fallback cycle.
/// Each step writes "[MTSelfTest] RESULT ..." lines; with debug mode the plugin also writes
/// "[MauiMTAdmob] Banner request: ..." for every AdMob request, so the console shows when AdMob was asked.
/// Takes about 12 minutes ("long" adds the 5-minute retry: about 20).
/// </summary>
public class BannerDeviceTestPage : ContentPage
{
    static readonly bool IsAndroid = DeviceInfo.Platform == DevicePlatform.Android;
    static readonly string TestBannerId = IsAndroid ? "ca-app-pub-3940256099942544/6300978111" : "ca-app-pub-3940256099942544/2934735716";

    // A unit id that doesn't exist: every request fails at once, like a no-fill.
    const string NoFillId = "ca-app-pub-3940256099942544/0000000000";

    static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(30);

    readonly VerticalStackLayout _results = new() { Spacing = 4, Padding = 12 };
    readonly Grid _slot = new() { Padding = new Thickness(0, 8) };
    readonly List<string> _logLines = [];
    readonly Stopwatch _clock = Stopwatch.StartNew();
    int _pass, _fail;
    bool _started;

    IMTAdmob Ads => CrossMauiMTAdmob.Current;
    SelfTestRecorder Recorder => SelfTest.Recorder;

    public BannerDeviceTestPage()
    {
        Title = "Banner device test";
        var results = new ScrollView { Content = _results };
        Grid.SetRow(_slot, 1);
        Grid.SetRow(results, 2);
        Content = new Grid
        {
            RowDefinitions = [new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star)],
            Children =
            {
                new Label { Text = "MTAdmob banner device test", FontSize = 22, FontAttributes = FontAttributes.Bold, Padding = new Thickness(12, 12, 12, 0) },
                _slot,
                results,
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_started)
            return;
        _started = true;

        try
        {
            await RunAsync();
        }
        catch (Exception ex)
        {
            Report("runner", false, $"unhandled {ex.GetType().Name}: {ex.Message}");
        }
        finally
        {
            Ads.BannerFallback = null;
            Finish();
        }
    }

    async Task RunAsync()
    {
        if (!await InitialiseAsync())
            return;

        Ads.AreOpenAdsEnabled = false;
        Report("environment", null,
            $"lib={typeof(CrossMauiMTAdmob).Assembly.GetName().Name} platform={DeviceInfo.Platform} os={DeviceInfo.VersionString} " +
            $"model={DeviceInfo.Model} sdk={SafeGet(Ads.GetSdkVersion)} licensed={Ads.IsLicensed} skipConsent={Ads.SkipConsent}");

        // Without a fallback: banners behave as before 3.1.0.
        Ads.BannerFallback = null;
        await PlainBannerAsync();
        await CollapsibleBannerAsync();
        await HiddenAtStartAsync();
        await ClosedMidLoadAsync();
        await NoFillWithoutFallbackAsync();

        // With a fallback.
        await FallbackCycleAsync();
        await FallbackPausedWhileHiddenAsync();
        await UseFallbackOffAsync();
    }

    // ---- consent -------------------------------------------------------------------------------------------

    async Task<bool> InitialiseAsync()
    {
        var sw = Stopwatch.StartNew();

        // SkipConsent with initialiseConsentAtStartup off (the iOS sample's setting): ads must not start until the
        // app calls InitialiseConsent(), and the plugin says so in the console.
        if (SelfTest.SkipConsent && Recorder.Since(DateTime.MinValue, "MobileAdsInitialized").Count == 0)
        {
            var early = await Recorder.WaitAsync(DateTime.MinValue, TimeSpan.FromSeconds(8), "MobileAdsInitialized");
            Report("skipconsent-waits-for-app", null,
                early == null ? "ads not started before InitialiseConsent() (expected; console shows 'Ads not started')" : "ads started on their own");
        }

        if (Recorder.Since(DateTime.MinValue, "MobileAdsInitialized").Count == 0)
            Ads.InitialiseConsent();

        SelfTest.Log("WAIT consent: the form, if shown, needs a tap");
        var hit = await Recorder.WaitAsync(DateTime.MinValue, TimeSpan.FromMinutes(3), "MobileAdsInitialized");
        Report("initialise", hit != null, $"{sw.ElapsedMilliseconds}ms consentInitialised={Ads.IsConsentInitialised}");
        return hit != null;
    }

    // ---- without a fallback --------------------------------------------------------------------------------

    async Task PlainBannerAsync()
    {
        var since = DateTime.UtcNow;
        var probe = Attach(new MTAdView { AdsId = TestBannerId });
        var result = await probe.WaitResultAsync(LoadTimeout);
        var impression = result == "loaded" && await probe.WaitImpressionAsync(TimeSpan.FromSeconds(10));
        var paid = await WaitForBannerPaidAsync(since, TimeSpan.FromSeconds(10));
        Report("plain-banner", result == "loaded" && impression,
            $"{result} impression={impression} paid={(paid != null ? paid.Detail : "none")} size={Size(probe.View)}");

        // Refresh is set on the ad unit; Google's test units may or may not refresh. Report what happens.
        var refreshed = await probe.WaitLoadedCountAsync(2, TimeSpan.FromSeconds(75));
        Report("plain-banner-refresh", null, refreshed ? "a second ad loaded within 75 s (refresh works)" : "no refresh within 75 s (the test unit may not refresh)");

        Detach(probe);
    }

    async Task CollapsibleBannerAsync()
    {
        // The handler's own first load uses DefaultBannerMode.
        Ads.DefaultBannerMode = CollapsibleBannerMode.Bottom;
        try
        {
            var view = new MTAdView { AdsId = TestBannerId };
            var probe = Attach(view);
            var result = await probe.WaitResultAsync(LoadTimeout);
            await Task.Delay(3000);
            Report("collapsible-banner", result == "loaded", $"{result} size={Size(view)} (collapsible bottom)");
            Detach(probe);
        }
        finally
        {
            Ads.DefaultBannerMode = CollapsibleBannerMode.None;
        }
    }

    async Task HiddenAtStartAsync()
    {
        var view = new MTAdView { AdsId = TestBannerId, IsVisible = false };
        var probe = Attach(view);
        var early = await probe.WaitResultAsync(TimeSpan.FromSeconds(10));
        view.IsVisible = true;
        var result = early == "timeout" ? await probe.WaitResultAsync(LoadTimeout) : early;
        Report("hidden-at-start", early == "timeout" && result == "loaded",
            early == "timeout" ? $"no request while hidden; after showing: {result}" : $"loaded while hidden: {early}");
        Detach(probe);
    }

    async Task ClosedMidLoadAsync()
    {
        // A page closed while its banner is loading: the load/consent callback arrives after the handler went
        // ("VirtualView cannot be null here" before 3.1.0). Passing = the app is still alive afterwards.
        int[] delays = [0, 50, 150, 300, 600, 1000];
        foreach (var ms in delays)
        {
            var probe = Attach(new MTAdView { AdsId = TestBannerId });
            await Task.Delay(ms);
            Detach(probe);
        }
        await Task.Delay(TimeSpan.FromSeconds(10));
        Report("closed-mid-load", true, $"{delays.Length} banners removed {string.Join("/", delays)} ms after attaching; still running 10 s later");
    }

    async Task NoFillWithoutFallbackAsync()
    {
        var probe = Attach(new MTAdView { AdsId = NoFillId });
        var result = await probe.WaitResultAsync(LoadTimeout);
        await Task.Delay(TimeSpan.FromSeconds(70));
        Report("no-fill-without-fallback", result.StartsWith("failed") && probe.Callbacks == 1,
            $"{result}; callbacks in 70 s after it: {probe.Callbacks - 1} (the plugin retries nothing without a fallback)");
        Detach(probe);
    }

    // ---- with a fallback -----------------------------------------------------------------------------------

    async Task FallbackCycleAsync()
    {
        var fallback = new RecordingFallback(this);
        Ads.BannerFallback = fallback;

        var view = new MTAdView { AdsId = NoFillId };
        var probe = Attach(view);

        // 1. First failure → fallback.
        var first = await probe.WaitResultAsync(LoadTimeout);
        var shown1 = await fallback.WaitShownAsync(1, TimeSpan.FromSeconds(10));
        Report("fallback-shown", first.StartsWith("failed") && shown1,
            $"{first}; fallback asked {fallback.LastRequest} size={Size(view)}");
        var shownAt = _clock.Elapsed;

        // 2. After ~60 s: fallback removed, a fresh AdMob view tries (and fails again), fallback back.
        var removed1 = await fallback.WaitRemovedAsync(1, TimeSpan.FromSeconds(80));
        var retry1At = _clock.Elapsed - shownAt;
        var second = await probe.WaitResultAsync(LoadTimeout);
        var shown2 = await fallback.WaitShownAsync(2, TimeSpan.FromSeconds(10));
        Report("fallback-retry-60s", removed1 && second.StartsWith("failed") && shown2 && Near(retry1At, 60),
            $"retry after {retry1At.TotalSeconds:0} s; {second}; fallback back={shown2}; AdMob callbacks while the fallback showed: {probe.CallbacksBetweenFallback}");

        // 3. Switch to a filling unit; the next try (~2 min) loads it and the cycle ends.
        view.AdsId = TestBannerId;
        var shown2At = _clock.Elapsed;
        var since = DateTime.UtcNow;
        var removed2 = await fallback.WaitRemovedAsync(2, TimeSpan.FromSeconds(140));
        var retry2At = _clock.Elapsed - shown2At;
        var third = await probe.WaitResultAsync(LoadTimeout);
        var impression = third == "loaded" && await probe.WaitImpressionAsync(TimeSpan.FromSeconds(10));
        var paid = await WaitForBannerPaidAsync(since, TimeSpan.FromSeconds(10));
        Report("fallback-retry-2min-fills", removed2 && third == "loaded" && impression && Near(retry2At, 120),
            $"retry after {retry2At.TotalSeconds:0} s; {third} impression={impression} paid={(paid != null ? paid.Detail : "none")} size={Size(view)}");

        // 4. Once AdMob has shown an ad, the fallback never comes back for this banner.
        await Task.Delay(TimeSpan.FromSeconds(SelfTest.Long ? 330 : 70));
        Report("fallback-stays-away", fallback.Shown == 2,
            $"fallback shown {fallback.Shown} times in total; AdMob loads {probe.Loaded}, failures {probe.Failed}");

        Detach(probe);
        Ads.BannerFallback = null;
    }

    async Task FallbackPausedWhileHiddenAsync()
    {
        var fallback = new RecordingFallback(this);
        Ads.BannerFallback = fallback;
        var view = new MTAdView { AdsId = NoFillId };
        var probe = Attach(view);

        await probe.WaitResultAsync(LoadTimeout);
        await fallback.WaitShownAsync(1, TimeSpan.FromSeconds(10));
        await Task.Delay(TimeSpan.FromSeconds(10));
        view.IsVisible = false;
        var before = probe.Callbacks;
        await Task.Delay(TimeSpan.FromSeconds(80)); // the 60 s retry falls due meanwhile
        var hiddenCallbacks = probe.Callbacks - before;
        var hiddenRemovals = fallback.Removed;
        view.IsVisible = true;
        var resumed = await fallback.WaitRemovedAsync(1, TimeSpan.FromSeconds(15));
        Report("fallback-paused-while-hidden", hiddenCallbacks == 0 && hiddenRemovals == 0 && resumed,
            $"while hidden 80 s: AdMob callbacks {hiddenCallbacks}, retries {hiddenRemovals}; retry after showing again={resumed}");

        Detach(probe);
        Ads.BannerFallback = null;
    }

    async Task UseFallbackOffAsync()
    {
        var fallback = new RecordingFallback(this);
        Ads.BannerFallback = fallback;
        var probe = Attach(new MTAdView { AdsId = NoFillId, UseFallback = false });
        var result = await probe.WaitResultAsync(LoadTimeout);
        await Task.Delay(TimeSpan.FromSeconds(5));
        Report("use-fallback-off", result.StartsWith("failed") && fallback.Shown == 0, $"{result}; fallback shown {fallback.Shown}");
        Detach(probe);
        Ads.BannerFallback = null;
    }

    // ---- helpers -------------------------------------------------------------------------------------------

    static bool Near(TimeSpan actual, double seconds) => actual.TotalSeconds >= seconds - 5 && actual.TotalSeconds <= seconds + 20;

    static string Size(View view) => $"{view.Width:0}x{view.Height:0}";

    async Task<SelfTestRecorder.Entry?> WaitForBannerPaidAsync(DateTime since, TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < deadline)
        {
            var hit = Recorder.Since(since, "AdPaid").FirstOrDefault(p => p.Detail.StartsWith("format=Banner", StringComparison.Ordinal));
            if (hit != null)
                return hit;
            await Task.Delay(200);
        }
        return null;
    }

    BannerProbe Attach(MTAdView view)
    {
        var probe = new BannerProbe(view, this);
        _slot.Clear();
        _slot.Add(view);
        Log($"attach {view.AdsId} visible={view.IsVisible}");
        return probe;
    }

    void Detach(BannerProbe probe)
    {
        _slot.Remove(probe.View);
        probe.View.Handler?.DisconnectHandler();
        Log("detach");
    }

    void Log(string text) => SelfTest.Log($"T+{_clock.Elapsed.TotalSeconds:0.0}s {text}");

    void Report(string step, bool? ok, string detail)
    {
        var status = ok switch { true => "PASS", false => "FAIL", null => "INFO" };
        if (ok == true) _pass++;
        else if (ok == false) _fail++;

        var line = $"RESULT {step} {status} T+{_clock.Elapsed.TotalSeconds:0}s {detail}";
        SelfTest.Log(line);
        _logLines.Add(line);
        _results.Add(new Label
        {
            Text = $"{status}  {step}  {detail}",
            FontSize = 12,
            TextColor = status switch { "PASS" => Colors.Green, "FAIL" => Colors.Red, _ => Colors.Gray },
        });
    }

    void Finish()
    {
        var summary = $"SUMMARY pass={_pass} fail={_fail}";
        SelfTest.Log(summary);
        SelfTest.Log("DONE");
        _logLines.Add(summary);
        _results.Insert(0, new Label { Text = summary, FontAttributes = FontAttributes.Bold });
        try
        {
            File.WriteAllLines(Path.Combine(FileSystem.AppDataDirectory, "banner-test.log"), _logLines);
        }
        catch (Exception ex)
        {
            SelfTest.Log($"could not write banner-test.log: {ex.Message}");
        }
    }

    static object? SafeGet<T>(Func<T> get)
    {
        try { return get(); }
        catch (Exception ex) { return $"error:{ex.GetType().Name}"; }
    }

    /// <summary>Counts one banner's AdMob callbacks (one per request) and remembers whether the fallback was up.</summary>
    sealed class BannerProbe
    {
        readonly BannerDeviceTestPage _page;
        TaskCompletionSource<string> _result = New<string>();
        TaskCompletionSource _impression = New();
        int _loadedCount;
        TaskCompletionSource _loadedTarget = New();
        int _loadedTargetCount = int.MaxValue;

        public BannerProbe(MTAdView view, BannerDeviceTestPage page)
        {
            View = view;
            _page = page;
            view.AdsLoaded += (_, _) =>
            {
                Loaded++;
                _loadedCount++;
                OnCallback("AdsLoaded");
                _result.TrySetResult("loaded");
                if (_loadedCount >= _loadedTargetCount)
                    _loadedTarget.TrySetResult();
            };
            view.AdsFailedToLoad += (_, e) =>
            {
                Failed++;
                OnCallback($"AdsFailedToLoad {e.ErrorCode}: {e.ErrorMessage}");
                _result.TrySetResult($"failed code={e.ErrorCode}");
            };
            view.AdsImpression += (_, _) =>
            {
                _page.Log("AdsImpression");
                _impression.TrySetResult();
            };
        }

        public MTAdView View { get; }
        public int Loaded { get; private set; }
        public int Failed { get; private set; }
        public int Callbacks => Loaded + Failed;

        /// <summary>AdMob callbacks that arrived while a fallback view was in the slot (must stay 0).</summary>
        public int CallbacksBetweenFallback { get; private set; }

        void OnCallback(string what)
        {
            if (_page._activeFallback?.IsUp == true)
                CallbacksBetweenFallback++;
            _page.Log(what);
        }

        /// <summary>The next AdMob result; one that arrived since the last wait counts.</summary>
        public async Task<string> WaitResultAsync(TimeSpan timeout)
        {
            var task = _result.Task;
            var done = await Task.WhenAny(task, Task.Delay(timeout)) == task;
            var result = done ? task.Result : "timeout";
            _result = New<string>();
            return result;
        }

        public async Task<bool> WaitImpressionAsync(TimeSpan timeout)
        {
            var task = _impression.Task;
            var done = await Task.WhenAny(task, Task.Delay(timeout)) == task;
            _impression = New();
            return done;
        }

        public async Task<bool> WaitLoadedCountAsync(int count, TimeSpan timeout)
        {
            if (_loadedCount >= count)
                return true;
            _loadedTargetCount = count;
            _loadedTarget = New();
            return await Task.WhenAny(_loadedTarget.Task, Task.Delay(timeout)) == _loadedTarget.Task;
        }

        static TaskCompletionSource<T> New<T>() => new(TaskCreationOptions.RunContinuationsAsynchronously);
        static TaskCompletionSource New() => new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    RecordingFallback? _activeFallback;

    /// <summary>A fallback that records when it is shown and removed.</summary>
    sealed class RecordingFallback : IMTBannerFallback
    {
        readonly BannerDeviceTestPage _page;

        public RecordingFallback(BannerDeviceTestPage page)
        {
            _page = page;
            page._activeFallback = this;
        }

        public int Shown { get; private set; }
        public int Removed { get; private set; }
        public bool IsUp => Shown > Removed;
        public string LastRequest { get; private set; } = "";

        public Task<View?> CreateViewAsync(MTBannerFallbackRequest request, CancellationToken cancellationToken)
        {
            Shown++;
            LastRequest = $"{request.Width:0}x{request.Height:0}";
            _page.Log($"FALLBACK shown #{Shown} {LastRequest}");
            View view = new Border
            {
                BackgroundColor = Colors.DarkSlateBlue,
                StrokeThickness = 0,
                Content = new Label { Text = $"Fallback #{Shown}", TextColor = Colors.White, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center }
            };
            return Task.FromResult<View?>(view);
        }

        public void OnViewRemoved(View view)
        {
            Removed++;
            _page.Log($"FALLBACK removed #{Removed} (AdMob try next)");
        }

        public Task<bool> WaitShownAsync(int count, TimeSpan timeout) => WaitAsync(() => Shown >= count, timeout);
        public Task<bool> WaitRemovedAsync(int count, TimeSpan timeout) => WaitAsync(() => Removed >= count, timeout);

        static async Task<bool> WaitAsync(Func<bool> condition, TimeSpan timeout)
        {
            var deadline = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < deadline)
            {
                if (condition())
                    return true;
                await Task.Delay(200);
            }
            return condition();
        }
    }
}
