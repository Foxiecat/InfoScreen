using System.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using RG15.Client.Models;
using RG15.Client.Services;

namespace RG15.Client.Components;

public partial class FirmaForm : ComponentBase
{
    [Inject] public ImageStorageService SaveImage { get; set; }
    [Parameter, EditorRequired] public CompanyRequest Request { get; set; } = null!;
    [Parameter] public EventCallback OnValidSubmit { get; set; }
    [Parameter] public string SubmitLabel { get; set; } = "Lagre";

    private EditContext? _editContext;

    protected override void OnParametersSet()
    {
        if (_editContext is null || _editContext.Model != Request)
            _editContext = new EditContext(Request) ?? throw new NoNullAllowedException("EditContext is null");
    }

    private async Task HandleLogoChange(InputFileChangeEventArgs e)
    {
        Request.Logo = await SaveImage.SaveImageAsync(e.File, "logos");
    }

    public async Task HandleKartChange(InputFileChangeEventArgs e)
    {
        Request.Map = await SaveImage.SaveImageAsync(e.File, "maps");
    }
}