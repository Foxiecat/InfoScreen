using Microsoft.AspNetCore.Components;

namespace InfoScreen.Client.Components;

public partial class Confirm : ComponentBase
{
    [Parameter] public string Caption { get; set; }
    [Parameter] public EventCallback OnConfirmed { get; set; }
    private string _displayStyle = "none";

    public void Show()
    {
        _displayStyle = "block";
        StateHasChanged();
    }

    private async Task ButtonClicked(bool yes)
    {
        _displayStyle = "none";
        if (yes) await OnConfirmed.InvokeAsync();
    }
}