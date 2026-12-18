namespace OverTranslate.Services;

/// <summary>Tracks uninterrupted outside time using a monotonic clock supplied by the caller.</summary>
internal sealed class PointerLeaveCountdown
{
    private long? _outsideSince;

    public void Reset() => _outsideSince = null;

    public bool ShouldClose(bool eligible, bool inside, long nowMs, int delayMs)
    {
        if (!eligible || inside)
        {
            Reset();
            return false;
        }

        _outsideSince ??= nowMs;
        return nowMs - _outsideSince.Value >= Math.Clamp(delayMs, 100, 60000);
    }
}
