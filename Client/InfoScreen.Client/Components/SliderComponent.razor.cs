using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace InfoScreen.Client.Components;

public partial class SliderComponent : IDisposable
{
    [Parameter] public List<string> Images { get; set; } = [];
    [Parameter] public EventCallback OnClick { get; set; }

    private int _currentIndex = 0;
    private Timer? _timer;
    private double _touchStartX;
    private double _touchStartY;
    private double _touchCurrentX;
    private double _touchCurrentY;
    private bool _touchActive;
    private bool _suppressClick;

    private const double SwipeThresholdPx = 50;

    private string SlideTransform => $"translateX(-{_currentIndex * 100}%)";

    protected override void OnInitialized()
    {
        _timer = new Timer(_ =>
        {
            if (Images.Count <= 1)
            {
                return;
            }

            _currentIndex = (_currentIndex + 1) % Images.Count;
            InvokeAsync(StateHasChanged);
        }, null, TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(3));
    }

    private void HandleTouchStart(TouchEventArgs e)
    {
        TouchPoint? touch = e.Touches.FirstOrDefault();
        if (touch is null)
        {
            return;
        }

        _touchActive = true;
        _touchStartX = touch.ClientX;
        _touchStartY = touch.ClientY;
        _touchCurrentX = touch.ClientX;
        _touchCurrentY = touch.ClientY;
        _suppressClick = false;
    }

    private void HandleTouchMove(TouchEventArgs e)
    {
        if (!_touchActive)
        {
            return;
        }

        TouchPoint? touch = e.Touches.FirstOrDefault();
        if (touch is null)
        {
            return;
        }

        _touchCurrentX = touch.ClientX;
        _touchCurrentY = touch.ClientY;
    }

    private void HandleTouchEnd(TouchEventArgs e)
    {
        if (!_touchActive)
        {
            return;
        }

        _touchActive = false;

        TouchPoint? touch = e.ChangedTouches.FirstOrDefault();
        if (touch is not null)
        {
            _touchCurrentX = touch.ClientX;
            _touchCurrentY = touch.ClientY;
        }

        if (Images.Count <= 1)
        {
            return;
        }

        double deltaX = _touchCurrentX - _touchStartX;
        double deltaY = _touchCurrentY - _touchStartY;

        if (Math.Abs(deltaX) < SwipeThresholdPx || Math.Abs(deltaX) <= Math.Abs(deltaY))
        {
            return;
        }

        _suppressClick = true;

        if (deltaX < 0)
        {
            _currentIndex = (_currentIndex + 1) % Images.Count;
            return;
        }

        _currentIndex = (_currentIndex - 1 + Images.Count) % Images.Count;
    }

    private void HandleTouchCancel()
    {
        _touchActive = false;
    }

    private Task HandleImageClick()
    {
        if (_suppressClick)
        {
            _suppressClick = false;
            return Task.CompletedTask;
        }

        return OnClick.InvokeAsync();
    }

    public void Dispose() => _timer?.Dispose();
}
