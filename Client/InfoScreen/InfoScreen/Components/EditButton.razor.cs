using Microsoft.AspNetCore.Components;

namespace InfoScreen.Components;

public partial class EditButton : ComponentBase
{
    [Parameter] public EventCallback OnClick { get; set; }

    private async Task Edit()
    {
        await OnClick.InvokeAsync();
    }
}