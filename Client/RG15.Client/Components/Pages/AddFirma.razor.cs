using Microsoft.AspNetCore.Components;
using RG15.Client.HttpClients;
using RG15.Client.Models;
using RG15.Client.Services;

namespace RG15.Client.Components.Pages;

public partial class AddFirma : ComponentBase
{
    [Inject] public FirmaHttpClient Http { get; set; }
    [Inject] public NavigationManager Navigation { get; set; }
    public FirmaRequest Request = new();

    private async Task OnValidSubmit()
    {
        try
        {
            var content = await Request.ToMultipartFormDataContentAsync();

            Console.WriteLine($"Sending Navn={Request.Navn}, Etasje={Request.Etasje}, Info={Request.Info}, Epost={Request.Epost}, Telefon={Request.Telefon}");
            Console.WriteLine($"Logo={Request.Logo?.Name}");
            Console.WriteLine($"Kart={Request.Kart?.Name}");

            var success = await Http.CreateFirmaAsync(content);
            if (success.IsSuccessStatusCode)
            {
                Navigation.NavigateTo("/firmaliste");
            }
            else
            {
                var error = await success.Content.ReadAsStringAsync();

                Console.WriteLine($"Failed to add firma: {success.StatusCode}");
                Console.WriteLine($"Reason: {success.ReasonPhrase}");
                Console.WriteLine($"Details: {error}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding firma: {ex.Message}");
        }
    }
}