using System.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using InfoScreen.Client.Models;
using InfoScreen.Client.Services;

namespace InfoScreen.Client.Components;

public partial class CompanyForm : ComponentBase
{
    [Inject] public ImageStorageService ImageStorage { get; set; } = null!;
    [Parameter, EditorRequired] public CompanyRequest Request { get; set; } = null!;
    [Parameter] public EventCallback OnValidSubmit { get; set; }
    [Parameter] public string SubmitLabel { get; set; } = "Lagre";

    private EditContext? _editContext;
    private string? _oldLogoPath;
    private string? _oldMapPath;

    protected override void OnParametersSet()
    {
        if (_editContext is null || _editContext.Model != Request)
            _editContext = new EditContext(Request) ?? throw new NoNullAllowedException("EditContext is null");
    }

    private async Task HandleLogoChange(InputFileChangeEventArgs e)
    {
        _oldLogoPath = Request.Logo;
        Request.Logo = await ImageStorage.SaveImageAsync(e.File, "logos");

        if (_oldLogoPath != null && _oldLogoPath != Request.Logo)
            ImageStorage.RemoveImageAsync(_oldLogoPath);
        
        _editContext?.NotifyFieldChanged(_editContext.Field(nameof(Request.Logo)));
    }

    public async Task HandleKartChange(InputFileChangeEventArgs e)
    {
        _oldMapPath = Request.Map;
        Request.Map = await ImageStorage.SaveImageAsync(e.File, "maps");

        if (_oldMapPath != null && _oldMapPath != Request.Map)
            ImageStorage.RemoveImageAsync(_oldMapPath);
            
        _editContext?.NotifyFieldChanged(_editContext.Field(nameof(Request.Map)));
    }

    private static string ToAbsolutePath(string path) => $"/{path.TrimStart('/')}";
}
