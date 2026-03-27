using Microsoft.AspNetCore.Components;
using RG15.Client.Containers;
using RG15.Client.HttpClients;
using RG15.Client.Models;

namespace RG15.Client.Components.Pages;

public partial class Firmainfo : ComponentBase
{
    [Inject]
    FirmaHttpClient Http { get; set; }

    [Inject]
    FirmaStateContainer FirmaState { get; set; }

    [Inject]
    NavigationManager Navigation { get; set; }

    [Parameter]
    public Guid Id { get; set; }
    private Confirm _confirm;
    private Firma? selectedFirma;

    protected override async Task OnInitializedAsync()
    {
        selectedFirma = FirmaState.Value;

        if (selectedFirma == null || selectedFirma.Id != Id)
        {
            selectedFirma = await Http.GetFirmaByIdAsync(Id);
            if (selectedFirma != null)
            {
                FirmaState.SetValue(selectedFirma);
            }
        }
    }

    private void ShowConfirm() => _confirm.Show();

    public void RedirectToFirmaliste()
    {
        FirmaState.Value = null;
        Navigation.NavigateTo("/firmaliste");
    }

    private void EditFirma()
    {
        Navigation.NavigateTo($"/edit/{selectedFirma.Id}");
    }

    private async Task DeleteFirma()
    {
        HttpResponseMessage success = await Http.DeleteFirmaAsync(Id);
        if (success.IsSuccessStatusCode)
        {
            RedirectToFirmaliste();
        }
        else
        {
            string error = await success.Content.ReadAsStringAsync();

            Console.WriteLine($"Failed to delete Firma: {success.StatusCode}");
            Console.WriteLine($"Reason: {success.ReasonPhrase}");
            Console.WriteLine($"Details: {error}");
        }
    }
}