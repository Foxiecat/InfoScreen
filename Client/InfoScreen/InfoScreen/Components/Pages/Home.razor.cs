using InfoScreen.Authentication;
using InfoScreen.Ui;
using Microsoft.AspNetCore.Components;

namespace InfoScreen.Components.Pages;

public partial class Home : ComponentBase
{
    [CascadingParameter]
    public LayoutOrientation Orientation { get; set; }

    private static readonly IReadOnlyList<string> DefaultSliderImages =
    [
        "/gfx/sliderimg3.png",
        "/gfx/sliderimg2.png",
    ];

    [Inject]
    public CustomAuthenticationStateProvider AuthProvider { get; set; }

    [Inject]
    public NavigationManager Navigation { get; set; }

    [Inject]
    public IConfiguration Configuration { get; set; } = null!;

    private List<string> sliderImages = [];
    private string BrandName => Configuration["UiSettings:BrandName"] ?? "InfoScreen";
    private string BrandTagline => Configuration["UiSettings:BrandTagline"] ?? "Finn bedrifter raskt";

    protected override void OnInitialized()
    {
        sliderImages = ResolveSliderImages();
    }

    private async Task Logout()
    {
        await AuthProvider.Logout();
    }

    public void RedirectToFirmaliste()
    {
        Navigation.NavigateTo("/firmaliste");
    }

    private List<string> ResolveSliderImages()
    {
        List<string> configured = ReadImageList("UiSettings:SliderImages");
        if (configured.Count > 0)
        {
            return configured;
        }

        return DefaultSliderImages.ToList();
    }

    private List<string> ReadImageList(string sectionPath)
    {
        return [..
            Configuration
                .GetSection(sectionPath)
                .GetChildren()
                .Select(item => item.Value?.Trim())
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => EnsureAbsolutePath(value!))
        ];
    }

    private static string EnsureAbsolutePath(string path)
    {
        if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            return path;
        }

        return $"/{path.TrimStart('/')}";
    }
}
