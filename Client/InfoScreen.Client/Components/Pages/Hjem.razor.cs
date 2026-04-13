using Microsoft.AspNetCore.Components;
using InfoScreen.Client.Authentication;

namespace InfoScreen.Client.Components.Pages;

public partial class Hjem : ComponentBase
{
    [Inject]
    public CustomAuthenticationStateProvider AuthProvider { get; set; }

    [Inject]
    public NavigationManager Navigation { get; set; }

    private List<string> sliderImages = ["gfx/sliderimg3.png", "gfx/sliderimg2.png"];

    private async Task Logout()
    {
        await AuthProvider.Logout();
    }

    public void RedirectToFirmaliste()
    {
        Navigation.NavigateTo("/firmaliste");
    }
}