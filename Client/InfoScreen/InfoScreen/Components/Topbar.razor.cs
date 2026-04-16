using InfoScreen.Authentication;
using InfoScreen.Ui;
using Microsoft.AspNetCore.Components;

namespace InfoScreen.Components;

public partial class Topbar
{
    [CascadingParameter]
    public LayoutOrientation Orientation { get; set; }

    [Inject]
    public CustomAuthenticationStateProvider AuthProvider { get; set; } = null!;

    [Inject]
    public NavigationManager Navigation { get; set; } = null!;

    [Inject]
    public IConfiguration Configuration { get; set; } = null!;

    [Parameter, EditorRequired]
    public string NavigateTo { get; set; }

    [Parameter]
    public EventCallback OnClick { get; set; }

    [Parameter]
    public bool ShowSearch { get; set; }

    [Parameter]
    public EventCallback<string> OnSearch { get; set; }

    private bool IsKioskMode => Configuration.GetValue<bool>("UiSettings:KioskMode");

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
