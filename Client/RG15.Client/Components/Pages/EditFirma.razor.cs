using Microsoft.AspNetCore.Components;
using RG15.Client.Containers;
using RG15.Client.HttpClients;
using RG15.Client.Models;
using RG15.Client.Services;

namespace RG15.Client.Components.Pages;

public partial class EditFirma
{
    [Inject]
    FirmaHttpClient Http { get; set; }

    [Inject]
    FirmaStateContainer FirmaState { get; set; }

    [Inject]
    NavigationManager Navigation { get; set; }

    [Parameter]
    public Guid Id { get; set; }
    public FirmaRequest Request = new();
    private Confirm _confirm;

    protected override async Task OnInitializedAsync()
    {
        FirmaState.Value ??= await Http.GetFirmaByIdAsync(Id);

        Request.Navn = FirmaState.Value.Navn;
        Request.Etasje = FirmaState.Value.Etasje;
        Request.Info = FirmaState.Value.Info;
        Request.Epost = FirmaState.Value.Epost;
        Request.Telefon = FirmaState.Value.Telefon;
    }

    private void ShowConfirm() => _confirm.Show();

    private async Task OnValidSubmit()
    {
        var content = await Request.ToMultipartFormDataContentAsync();

        var success = await Http.UpdateFirmaAsync(Id, content);
        if (success.IsSuccessStatusCode)
        {
            Tilbake();
        }
        else
        {
            var error = await success.Content.ReadAsStringAsync();

            Console.WriteLine($"Failed to add firma: {success.StatusCode}");
            Console.WriteLine($"Reason: {success.ReasonPhrase}");
            Console.WriteLine($"Details: {error}");
        }
    }

    private void Tilbake()
    {
        Navigation.NavigateTo($"/{Id}");
    }
}
