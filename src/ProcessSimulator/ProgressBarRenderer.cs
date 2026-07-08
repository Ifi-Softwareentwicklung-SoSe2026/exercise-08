using System;

namespace ProcessSimulator;

internal sealed class ProgressBarRenderer
{
    private readonly int _width;

    public ProgressBarRenderer(int width)
    {
        _width = Math.Max(1, width);
    }

    public string Render(int percent)
    {
        int clampedPercent = Math.Clamp(percent, 0, 100);
        int filled = clampedPercent * _width / 100;

        string filledPart = new('█', filled);
        string emptyPart = new(' ', _width - filled);
        return $"[{filledPart}{emptyPart}]";
    }
}