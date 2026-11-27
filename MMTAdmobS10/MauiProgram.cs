using Microsoft.Extensions.Logging;
using Plugin.MauiMtAdmob;
#if BEEAPPIE
using BeeAppie.Maui;
#endif

namespace MMTAdmobSample10;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiMTAdmob()
#if BEEAPPIE
            // BeeAppie promos in banner slots AdMob can't fill: every MTAdView gets them (UseFallback="False" turns one off).
            .UseBeeAppie(BeeAppieSettings.AppKey, o => o.BaseAddress = BeeAppieSettings.ApiUrl)
            .UseBeeAppieUI()
            .UseBeeAppiePromos()
#endif
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}