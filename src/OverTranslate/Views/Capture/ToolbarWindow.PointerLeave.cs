using System.Windows;
using System.Windows.Threading;
using OverTranslate.Services;

namespace OverTranslate.Views.Capture;

public partial class ToolbarWindow
{
    private readonly PointerLeaveCountdown _pointerLeaveCountdown = new();
    private DispatcherTimer? _pointerLeaveTimer;

    private void InitializePointerLeaveAutoClose()
    {
        var capture = SettingsService.Instance.Current.Capture;
        LeaveSeconds.Value = Math.Clamp(capture.AutoCloseDelayMs, 100, 5000) / 1000.0;
        var saveDelay = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
        void FlushDelay()
        {
            if (!saveDelay.IsEnabled) return;
            saveDelay.Stop();
            SettingsService.Instance.Save();
        }
        saveDelay.Tick += (_, _) => FlushDelay();
        Closed += (_, _) => FlushDelay();
        LeaveSeconds.ValueChanged += (_, _) =>
        {
            _pointerLeaveCountdown.Reset();
            capture.AutoCloseDelayMs = (int)Math.Round(LeaveSeconds.Value * 1000);
            saveDelay.Stop();
            saveDelay.Start();
        };
        Loaded += (_, _) =>
        {
            if (_pointerLeaveTimer != null) return;
            _pointerLeaveTimer = new DispatcherTimer(DispatcherPriority.Background, Dispatcher)
            {
                Interval = TimeSpan.FromMilliseconds(25)
            };
            _pointerLeaveTimer.Tick += PointerLeaveTick;
            _pointerLeaveTimer.Start();
        };
        Closed += (_, _) => StopPointerLeaveTimer();
    }

    private void StopPointerLeaveTimer()
    {
        if (_pointerLeaveTimer == null) return;
        _pointerLeaveTimer.Stop();
        _pointerLeaveTimer.Tick -= PointerLeaveTick;
        _pointerLeaveTimer = null;
        _pointerLeaveCountdown.Reset();
    }

    private void PointerLeaveTick(object? sender, EventArgs e)
    {
        var settings = SettingsService.Instance.Current.Capture;
        bool eligible = settings.CloseOnPointerLeave && IsVisible && IsLoaded &&
            _hasTranslated && !_isBusy && !_isSpeaking && !IsAnnotating &&
            !MorePopup.IsOpen && !SrcLangBox.IsDropDownOpen && !TgtLangBox.IsDropDownOpen &&
            !ProviderBox.IsDropDownOpen &&
            System.Windows.Forms.Control.MouseButtons == System.Windows.Forms.MouseButtons.None &&
            System.Windows.Input.Mouse.Captured == null;

        if (!eligible)
        {
            _pointerLeaveCountdown.Reset();
            return;
        }

        // The overlay is a full-desktop window. Its MouseLeave event does not represent
        // leaving the framed area, so compare the physical cursor against physical bounds.
        var cursor = System.Windows.Forms.Cursor.Position;
        var point = new System.Windows.Point(cursor.X, cursor.Y);
        var selection = new Rect(_selPhysLeft, _selPhysTop, _selPhysWidth, _selPhysHeight);
        var (toolbar, scale) = VisiblePhysicalBounds();

        // A small tolerance covers border pixels and the gap when moving between the surfaces.
        selection.Inflate(8 * scale, 8 * scale);
        toolbar.Inflate(8 * scale, 8 * scale);
        bool inside = selection.Contains(point) || toolbar.Contains(point);

        if (!_pointerLeaveCountdown.ShouldClose(true, inside, Environment.TickCount64,
                (int)Math.Round(LeaveSeconds.Value * 1000))) return;

        StopPointerLeaveTimer();
        CloseAllRequested?.Invoke(this, EventArgs.Empty);
    }
}
