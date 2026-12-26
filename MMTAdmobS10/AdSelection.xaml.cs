using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMTAdmobSample10;

public partial class AdSelection : ContentPage
{
    public AdSelection()
    {
        InitializeComponent();
#if BEEAPPIE
        BeeAppieButton.IsVisible = true;
#endif
    }

    private void AdMobButton(object? sender, EventArgs e)
    {
        Navigation.PushAsync(new MainPage());
    }

    private void AdManagerButton(object? sender, EventArgs e)
    {
        Navigation.PushAsync(new AdMPage());
    }

    private void BannerFallbackButton(object? sender, EventArgs e)
    {
        Navigation.PushAsync(new BannerFallbackPage());
    }

    private void BeeAppieButtonClicked(object? sender, EventArgs e)
    {
#if BEEAPPIE
        Navigation.PushAsync(new BeeAppiePromosPage());
#endif
    }
}
