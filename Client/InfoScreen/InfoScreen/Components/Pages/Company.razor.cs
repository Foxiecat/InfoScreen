using InfoScreen.Containers;
using InfoScreen.HttpClients;
using InfoScreen.Ui;
using Microsoft.AspNetCore.Components;

namespace InfoScreen.Components.Pages;

public partial class Company
{
    [CascadingParameter]
    public LayoutOrientation Orientation { get; set; }

    [Inject]
    CompanyHttpClient Http { get; set; } = null!;

    [Inject]
    CompanyStateContainer CompanyState { get; set; } = null!;

    [Inject]
    NavigationManager Navigation { get; set; } = null!;
    
    [Inject]
    IConfiguration Configuration { get; set; } = null!;

    [Parameter]
    public Guid Id { get; set; }
    private Confirm? _confirm;
    private Models.Company? selectedFirma;
    private static string _screenClass = "screen active";
    private bool IsKioskMode => Configuration.GetValue<bool>("UiSettings:KioskMode");

    protected override async Task OnInitializedAsync()
    {
        selectedFirma = CompanyState.Value;

        if (selectedFirma == null || selectedFirma.Id != Id)
        {
            try
            {
                selectedFirma = await Http.GetCompanyByIdAsync(Id);
            }
            catch
            {
                selectedFirma = null;
            }

            if (selectedFirma != null)
            {
                CompanyState.SetValue(selectedFirma);
            }
        }
    }

    private void ShowConfirm() => _confirm?.Show();

    public void RedirectToFirmaliste()
    {
        CompanyState.Value = null;
        Navigation.NavigateTo("/firmaliste");
    }

    private void EditFirma()
    {
        if (selectedFirma is null)
        {
            return;
        }

        Navigation.NavigateTo($"/edit/{selectedFirma.Id}");
    }

    private async Task DeleteFirma()
    {
        HttpResponseMessage success = await Http.DeleteCompanyAsync(Id);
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
