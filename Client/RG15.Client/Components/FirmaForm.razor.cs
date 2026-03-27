using System.Data;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using RG15.Client.Models;

namespace RG15.Client.Components;

public partial class FirmaForm : ComponentBase
{
    [Parameter, EditorRequired]
    public FirmaRequest Request { get; set; } = null!;

    [Parameter]
    public string? LogoPreviewUrl { get; set; }

    [Parameter]
    public string? KartPreviewUrl { get; set; }

    [Parameter]
    public EventCallback OnValidSubmit { get; set; }

    [Parameter]
    public string SubmitLabel { get; set; } = "Lagre";

    private EditContext _editContext = null!;
    private string? _logoPreviewUrl;
    private string? _kartPreviewUrl;

    protected override void OnParametersSet()
    {
        if (_editContext.Model != Request)
            _editContext = new EditContext(Request) ?? throw new NoNullAllowedException("EditContext is null");

        _logoPreviewUrl = LogoPreviewUrl;
        _kartPreviewUrl = KartPreviewUrl;
    }

    private async Task HandleLogoChange(InputFileChangeEventArgs e)
    {
        Request.Logo = e.File;
        _logoPreviewUrl = await CreatePreviewUrl(e.File);
    }

    public async Task HandleKartChange(InputFileChangeEventArgs e)
    {
        Request.Kart = e.File;
        _kartPreviewUrl = await CreatePreviewUrl(e.File);
    }

    private static async Task<string> CreatePreviewUrl(IBrowserFile file)
    {
        const string format = "image/png";
        IBrowserFile resizedImage = await file.RequestImageFileAsync(format, 300, 300);

        await using Stream stream = resizedImage.OpenReadStream();
        using MemoryStream ms = new();
        await stream.CopyToAsync(ms);

        return $"data:{format};base64,{Convert.ToBase64String(ms.ToArray())}";
    }
}