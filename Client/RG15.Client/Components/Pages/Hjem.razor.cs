using Microsoft.AspNetCore.Components;
using RG15.Client.Authentication;

namespace RG15.Client.Components.Pages;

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