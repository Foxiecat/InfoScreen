namespace RG15.Api.Features.Shared;

public static class GetBytesHelper
{
    public static byte[] GetByteArrayFromImage(IFormFile file)
    {
        using var target = new MemoryStream();
        file.CopyTo(target);
        return target.ToArray();
    }
}
