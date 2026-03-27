using Microsoft.AspNetCore.Components;

namespace RG15.Client.Components;

public partial class SliderComponent : IDisposable
{
    [Parameter] public List<string> Images { get; set; } = [];
    [Parameter] public EventCallback OnClick { get; set; }
    [Parameter] public int SlideWidth { get; set; } = 710;

    private int _currentIndex = 0;
    private Timer? _timer;

    protected override void OnInitialized()
    {
        _timer = new Timer(_ =>
        {
            _currentIndex = (_currentIndex + 1) % Images.Count;
            InvokeAsync(StateHasChanged);
        }, null, TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(3));
    }

    public void Dispose() => _timer?.Dispose();
}