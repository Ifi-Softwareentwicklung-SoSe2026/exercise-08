using System;
using System.Text;
using System.Threading;

namespace ProcessSimulator;

internal sealed class ConsoleGui
{
    private const int InteriorWidth = 80;
    private const int InteriorHeight = 50;
    private const int FrameLeft = 0;
    private const int FrameTop = 1;
    private const int FrameWidth = InteriorWidth + 2;
    private const int FrameHeight = InteriorHeight + 2;
    private const int TotalHeight = FrameTop + FrameHeight;

    private const int ProgressStartRow = 2;
    private const int ProgressStartColumn = 2;
    private const int WarningsStartRow = 32;
    private const int WarningsStartColumn = 2;
    private const int CompletedStartRow = 32;
    private const int CompletedStartColumn = 42;

    private int _warningLine;
    private int _completedSteps;
    private int _defaultProgressRowId;
    private readonly object _drawLock = new();

    public int UpdateDelayMs { get; }

    public int StepPauseDelayMs { get; }

    public ConsoleGui(int updateDelayMs = 120, int stepPauseDelayMs = 300)
    {
        UpdateDelayMs = Math.Max(10, updateDelayMs);
        StepPauseDelayMs = Math.Max(10, stepPauseDelayMs);
    }

    public void Initialize(string title)
    {
        lock (_drawLock)
        {
            TrySetOutputEncodingUtf8();
            TryConfigureConsole();
            TryClear();

            DrawCenteredTitle(title);
            DrawFrame();
            DrawStaticLabels();

            _warningLine = WarningsStartRow;
            _completedSteps = 0;
            _defaultProgressRowId = 0;
        }
    }

    public void ShowStepStarted(string step, int? progressRowId = null)
    {
        lock (_drawLock)
        {
            int resolvedRowId = ResolveProgressRowId(progressRowId);
            int targetRow = ProgressStartRow + resolvedRowId;
            WriteInFrame(ProgressStartColumn, targetRow, $"> {step}");
            _defaultProgressRowId = resolvedRowId;
        }
    }

    public void ShowProgress(string step, string bar, int percent, int? progressRowId = null)
    {
        lock (_drawLock)
        {
            int resolvedRowId = ResolveProgressRowId(progressRowId);
            int targetRow = ProgressStartRow + resolvedRowId;
            WriteInFrame(ProgressStartColumn, targetRow, $"> {step,-20} {bar} {percent,3}%");
            _defaultProgressRowId = resolvedRowId;
        }
    }

    public void ShowWarning(string warning)
    {
        lock (_drawLock)
        {
            WriteInFrameColored(WarningsStartColumn, _warningLine, warning, ConsoleColor.DarkYellow);
            _warningLine++;

            if (_warningLine > InteriorHeight - 2)
            {
                _warningLine = WarningsStartRow;
            }
        }
    }

    public void ShowStepCompleted(string step, int? progressRowId = null)
    {
        lock (_drawLock)
        {
            int resolvedRowId = ResolveProgressRowId(progressRowId);
            int row = CompletedStartRow + _completedSteps;
            if (row < InteriorHeight)
            {
                WriteInFrameColored(CompletedStartColumn, row, $"Completed: {step}", ConsoleColor.Cyan);
            }

            _completedSteps++;
            _defaultProgressRowId = progressRowId.HasValue
                ? resolvedRowId
                : Math.Min(resolvedRowId + 1, MaxProgressRowId());
        }
    }

    public void ShowProcessCompleted()
    {
        lock (_drawLock)
        {
            WriteInFrameColored(CompletedStartColumn, CompletedStartRow - 2, "All process steps completed.", ConsoleColor.Cyan);
        }
    }

    public void DelayForProgressTick()
    {
        Thread.Sleep(UpdateDelayMs);
    }

    public void DelayAfterStep()
    {
        Thread.Sleep(StepPauseDelayMs);
    }

    public void MoveCursorBelowUi()
    {
        lock (_drawLock)
        {
            try
            {
                int bufferHeight = Console.BufferHeight;
                if (bufferHeight <= 0)
                {
                    return;
                }

                int cursorTop = Math.Min(bufferHeight - 1, TotalHeight);
                Console.SetCursorPosition(0, cursorTop);
            }
            catch
            {
                // Ignore cursor placement failures on terminals without full cursor control.
            }
        }
    }

    private static void TryConfigureConsole()
    {
        // Linux terminals often reject buffer/window size operations with IOException.
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        try
        {
            int targetWidth = Math.Min(FrameWidth, Console.LargestWindowWidth);
            int targetHeight = Math.Min(TotalHeight + 1, Console.LargestWindowHeight);

            if (targetWidth <= 0 || targetHeight <= 0)
            {
                return;
            }

            if (Console.BufferWidth < targetWidth)
            {
                Console.BufferWidth = targetWidth;
            }

            if (Console.BufferHeight < targetHeight)
            {
                Console.BufferHeight = targetHeight;
            }

            Console.SetWindowSize(targetWidth, targetHeight);
        }
        catch
        {
            // Keep running with the current terminal size if resizing is unavailable.
        }
    }

    private static void TrySetOutputEncodingUtf8()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
        }
        catch
        {
            // Continue with existing encoding if the terminal cannot change it.
        }
    }

    private static void TryClear()
    {
        try
        {
            Console.Clear();
        }
        catch
        {
            // Continue without clearing when terminal does not support it.
        }
    }

    private static void DrawCenteredTitle(string title)
    {
        int usableWidth = FrameWidth;
        string trimmed = title.Length <= usableWidth ? title : title[..usableWidth];
        int leftPadding = Math.Max(0, (usableWidth - trimmed.Length) / 2);
        WriteAt(FrameLeft + leftPadding, 0, trimmed);
    }

    private static void DrawFrame()
    {
        string top = "┌" + new string('─', InteriorWidth) + "┐";
        string middle = "│" + new string(' ', InteriorWidth) + "│";
        string bottom = "└" + new string('─', InteriorWidth) + "┘";

        WriteAt(FrameLeft, FrameTop, top);
        for (int y = 1; y <= InteriorHeight; y++)
        {
            WriteAt(FrameLeft, FrameTop + y, middle);
        }

        WriteAt(FrameLeft, FrameTop + InteriorHeight + 1, bottom);
    }

    private static void DrawStaticLabels()
    {
        WriteInFrameStatic(ProgressStartColumn, 0, "Progress");
        WriteInFrameStatic(WarningsStartColumn, WarningsStartRow - 1, "Warnings");
        WriteInFrameStatic(CompletedStartColumn, CompletedStartRow - 1, "Completed Steps");
    }

    private static void WriteInFrameStatic(int x, int y, string text)
    {
        int targetX = FrameLeft + 1 + Math.Max(0, Math.Min(InteriorWidth - 1, x));
        int targetY = FrameTop + 1 + Math.Max(0, Math.Min(InteriorHeight - 1, y));
        int interiorAvailable = Math.Max(0, InteriorWidth - x);
        int consoleAvailable = GetWritableColumns(targetX);
        int maxLen = Math.Max(0, Math.Min(interiorAvailable, consoleAvailable));
        string safeText = text.Length > maxLen ? text[..maxLen] : text;
        WriteAt(targetX, targetY, safeText);
    }

    private void WriteInFrame(int x, int y, string text)
    {
        int clampedY = Math.Max(0, Math.Min(InteriorHeight - 1, y));
        int targetX = FrameLeft + 1 + Math.Max(0, Math.Min(InteriorWidth - 1, x));
        int availableWidth = Math.Max(0, Math.Min(InteriorWidth - x, GetWritableColumns(targetX)));

        if (availableWidth == 0)
        {
            return;
        }

        string safeText = text.Length > availableWidth ? text[..availableWidth] : text;
        string padded = safeText.PadRight(availableWidth);
        int targetY = FrameTop + 1 + clampedY;
        WriteAt(targetX, targetY, padded);
    }

    private void WriteInFrameColored(int x, int y, string text, ConsoleColor color)
    {
        ConsoleColor previousColor;
        bool canRestore = TryGetForegroundColor(out previousColor);

        TrySetForegroundColor(color);
        WriteInFrame(x, y, text);

        if (canRestore)
        {
            TrySetForegroundColor(previousColor);
        }
    }

    private static void WriteAt(int left, int top, string text)
    {
        try
        {
            if (top < 0 || top >= Console.BufferHeight)
            {
                return;
            }

            int maxColumns = GetWritableColumns(left);
            if (maxColumns <= 0)
            {
                return;
            }

            string visibleText = text.Length > maxColumns ? text[..maxColumns] : text;
            Console.SetCursorPosition(left, top);
            Console.Write(visibleText);
        }
        catch
        {
            // Ignore out-of-range cursor writes on smaller terminals.
        }
    }

    private static int GetWritableColumns(int left)
    {
        try
        {
            if (left < 0 || left >= Console.BufferWidth)
            {
                return 0;
            }

            return Console.BufferWidth - left;
        }
        catch
        {
            return 0;
        }
    }

    private static bool TryGetForegroundColor(out ConsoleColor color)
    {
        try
        {
            color = Console.ForegroundColor;
            return true;
        }
        catch
        {
            color = default;
            return false;
        }
    }

    private static void TrySetForegroundColor(ConsoleColor color)
    {
        try
        {
            Console.ForegroundColor = color;
        }
        catch
        {
            // Continue without color when terminal color control is unsupported.
        }
    }

    private int ResolveProgressRowId(int? requestedRowId)
    {
        if (!requestedRowId.HasValue)
        {
            return _defaultProgressRowId;
        }

        int rowId = requestedRowId.Value;
        return Math.Max(0, Math.Min(rowId, MaxProgressRowId()));
    }

    private static int MaxProgressRowId()
    {
        return Math.Max(0, (WarningsStartRow - 2) - ProgressStartRow);
    }
}