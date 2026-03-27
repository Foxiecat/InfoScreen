using Microsoft.AspNetCore.Components;
using RG15.Client.Authentication;

namespace RG15.Client.Components;

public partial class Topbar
{
    [Inject]
    public CustomAuthenticationStateProvider AuthProvider { get; set; }

    [Inject]
    public NavigationManager Navigation { get; set; }

    [Parameter, EditorRequired]
    public string NavigateTo { get; set; }

    [Parameter]
    public EventCallback OnClick { get; set; }

    [Parameter]
    public bool ShowSearch { get; set; }

    [Parameter]
    public EventCallback<string> OnSearch { get; set; }

    private async Task Tilbake()
    {
        await OnClick.InvokeAsync();
        Navigation.NavigateTo(NavigateTo);
    }

    private async Task SearchFirma(ChangeEventArgs e)
    {
        await OnSearch.InvokeAsync(e.Value?.ToString() ?? "");
    }

    private async Task Logout()
    {
        await AuthProvider.Logout();
        Navigation.NavigateTo("/");
    }
}