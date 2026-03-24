using RG15.Client.Models;

namespace RG15.Client.Services;

public record FirmaResponse(
    Guid Id,
    string Navn,
    string Etasje,
    string Info,
    string Epost,
    string Telefon);

public class FirmaService(HttpClient httpClient)
{
    private string BaseUrl => "http://localhost:5051";
    private string BuildMediaUrl(Guid id, string resource)
    {
        string relativePath = $"api/Firma/{id}/{resource}";

        if (httpClient.BaseAddress is null)
            return $"/{relativePath}";

        return new Uri(httpClient.BaseAddress, relativePath).ToString();
    }

    public async Task<List<Firma>> GetFirmaerAsync()
    {
        List<Firma>? firmaer = await httpClient.GetFromJsonAsync<List<Firma>>($"api/Firma");

        return firmaer?.Select(request => new Firma
        {
            Id = request.Id,
            Navn = request.Navn,
            Logo = $"{BaseUrl}/api/Firma/{request.Id}/logo",
            Etasje = request.Etasje,
            Info = request.Info,
            Epost = request.Epost,
            Telefon = request.Telefon,
            Kart = $"{BaseUrl}/api/Firma/{request.Id}/kart",
        }).ToList() ?? [];
    }

    public async Task<bool> DeleteFirmaAsync(Guid id)
    {
        HttpResponseMessage response = await httpClient.DeleteAsync($"api/Firma/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> SendBookingAsync(KontaktForm form)
    {
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("/api/bookings", form);
        return response.IsSuccessStatusCode;
    }
    public async Task<Firma?> GetFirmaByIdAsync(Guid id)
    {
        FirmaResponse? request = await httpClient.GetFromJsonAsync<FirmaResponse>($"api/Firma/{id}");

        if (request == null) return null;

        return new Firma
        {
            Id = request.Id,
            Navn = request.Navn,
            Logo = $"{BaseUrl}/api/Firma/{request.Id}/logo",
            Etasje = request.Etasje,
            Info = request.Info,
            Epost = request.Epost,
            Telefon = request.Telefon,
            Kart = $"{BaseUrl}/api/Firma/{request.Id}/kart",
        };
    }

    public async Task<bool> AddFirmaAsync(FirmaRequest request)
    {
        try
        {
            var content = new MultipartFormDataContent();

            if (!string.IsNullOrEmpty(request.Navn))
                content.Add(new StringContent(request.Navn), nameof(request.Navn));

            if (!string.IsNullOrEmpty(request.Etasje))
                content.Add(new StringContent(request.Etasje), nameof(request.Etasje));

            if (!string.IsNullOrEmpty(request.Info))
                content.Add(new StringContent(request.Info), nameof(request.Info));

            if (!string.IsNullOrEmpty(request.Epost))
                content.Add(new StringContent(request.Epost), nameof(request.Epost));

            if (!string.IsNullOrEmpty(request.Telefon))
                content.Add(new StringContent(request.Telefon), nameof(request.Telefon));

            var response = await httpClient.PostAsJsonAsync("api/Firma", request);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdateFirmaAsync(Guid id, FirmaRequest request)
    {
        try
        {
            var content = new MultipartFormDataContent();

            if (!string.IsNullOrEmpty(request.Navn))
                content.Add(new StringContent(request.Navn), nameof(request.Navn));

            if (!string.IsNullOrEmpty(request.Etasje))
                content.Add(new StringContent(request.Etasje), nameof(request.Etasje));

            if (!string.IsNullOrEmpty(request.Info))
                content.Add(new StringContent(request.Info), nameof(request.Info));

            if (!string.IsNullOrEmpty(request.Epost))
                content.Add(new StringContent(request.Epost), nameof(request.Epost));

            if (!string.IsNullOrEmpty(request.Telefon))
                content.Add(new StringContent(request.Telefon), nameof(request.Telefon));


            HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/Firma/{id}", request);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
