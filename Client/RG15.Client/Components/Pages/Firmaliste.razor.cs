using Microsoft.AspNetCore.Components;
using RG15.Client.Containers;
using RG15.Client.HttpClients;
using RG15.Client.Models;

namespace RG15.Client.Components.Pages;

public partial class Firmaliste : ComponentBase
{
    [Inject]
    public FirmaHttpClient Http { get; set; }

    [Inject]
    public FirmaStateContainer FirmaState { get; set; }

    [Inject]
    public NavigationManager Navigation { get; set; }

    private List<Firma> filteredFirmaer = [];
    private bool loadError = false;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            FirmaState.Values = await Http.GetFirmaAsync();
            filteredFirmaer = FirmaState.Values;
        }
        catch
        {
            loadError = true;
        }
    }

    private void AddFirma() => Navigation.NavigateTo("/addfirma");
    private void VisFirmainfo(Firma firma)
    {
        FirmaState.SetValue(firma);
        Navigation.NavigateTo($"/{firma.Id}");
    }

    private void SearchFirma(string query)
    {
        filteredFirmaer = [..
            FirmaState.Values
                .Where(f => f.Navn.Contains(query, StringComparison.OrdinalIgnoreCase))
        ];
    }
}