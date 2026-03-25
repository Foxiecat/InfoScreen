using System.Net.Http.Headers;
using RG15.Client.Models;

namespace RG15.Client.Services;

public static class FirmaRequestMapper
{
    public static async Task<MultipartFormDataContent> ToMultipartFormDataContentAsync(this FirmaRequest request)
    {
        var content = new MultipartFormDataContent();

        // Add text fields
        content.Add(new StringContent(request.Navn ?? string.Empty), "Navn");
        content.Add(new StringContent(request.Etasje ?? string.Empty), "Etasje");
        content.Add(new StringContent(request.Info ?? string.Empty), "Info");
        content.Add(new StringContent(request.Epost ?? string.Empty), "Epost");
        content.Add(new StringContent(request.Telefon ?? string.Empty), "Telefon");

        // Add files if selected
        if (request.Logo != null)
        {
            var logoContent = await CreateStreamContent(request.Logo);
            content.Add(logoContent, "Logo", request.Logo.Name);
        }

        if (request.Kart != null)
        {
            var kartContent = await CreateStreamContent(request.Kart);
            content.Add(kartContent, "Kart", request.Kart.Name);
        }

        return content;
    }

    private static async Task<StreamContent> CreateStreamContent(Microsoft.AspNetCore.Components.Forms.IBrowserFile file)
    {
        var memoryStream = new MemoryStream();
        await file.OpenReadStream().CopyToAsync(memoryStream);
        memoryStream.Position = 0;

        var streamContent = new StreamContent(memoryStream);
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
        return streamContent;
    }
}
