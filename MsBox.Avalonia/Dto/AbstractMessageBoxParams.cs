using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace MsBox.Avalonia.Dto;

public abstract class AbstractMessageBoxParams
{
    /// <summary>
    /// Window icon of app in title bar
    /// </summary>
    public WindowIcon WindowIcon { get; set; } = null;

    /// <summary>
    /// Ability of resizing window
    /// </summary>
    public bool CanResize { get; set; } = false;

    /// <summary>
    /// Show in center screen
    /// </summary>
    public bool ShowInCenter { get; set; } = true;

    /// <summary>
    /// Font in messagebox text
    /// </summary>
    public FontFamily FontFamily { get; set; } = FontFamily.Default;

    /// <summary>
    /// Title of window in title bar
    /// </summary>
    public string ContentTitle { get; set; } = string.Empty;

    /// <summary>
    /// Header of messagebox window
    /// </summary>
    public string ContentHeader { get; set; } = null;

    /// <summary>
    /// Main text of messagebox body
    /// </summary>
    public string ContentMessage { get; set; } = string.Empty;

    /// <summary>
    /// Whether to render the main text of messagebox body as Markdown text
    /// </summary>
    public bool Markdown { get; set; } = false;

    /// <summary>
    /// Minimal width of window (default 200)
    /// </summary>
    public double MinWidth { get; set; } = 200;

    /// <summary>
    /// Max width of window (default 600px to ensure text wrapping works correctly)
    /// </summary>
    public double MaxWidth { get; set; } = 600;

    /// <summary>
    /// Actual width of window
    /// </summary>
    public double Width { get; set; } = double.NaN;

    /// <summary>
    /// Minimum height of window (default 100)
    /// </summary>
    public double MinHeight { get; set; } = 100;

    /// <summary>
    /// Max height of window
    /// </summary>
    public double MaxHeight { get; set; } = double.PositiveInfinity;

    /// <summary>
    /// Actual height of window
    /// </summary>
    public double Height { get; set; } = double.NaN;

    /// <summary>
    /// Setup height and weight based on content
    /// </summary>
    /// <remarks>
    /// Content - text size and icon (image) size
    /// </remarks>
    public SizeToContent SizeToContent { get; set; } = SizeToContent.WidthAndHeight;

    /// <summary>
    /// Position window
    /// </summary>
    public WindowStartupLocation WindowStartupLocation { get; set; } = WindowStartupLocation.Manual;

    /// <summary>
    /// Determines system decorations (title bar, border, etc)
    /// </summary>
    public WindowDecorations WindowDecorations { get; set; } = WindowDecorations.Full;

    /// <summary>
    /// Window under all windows
    /// </summary>
    public bool Topmost { get; set; } = false;

    /// <summary>
    /// Hyperlink
    /// </summary>
    public HyperLinkParams HyperLinkParams { get; set; }

    /// <summary>
    /// Input
    /// </summary>
    public InputParams InputParams { get; set; }

    /// <summary>
    /// param to set closeOnClickAway
    /// </summary>
    public bool CloseOnClickAway { get; set; } = false;

    /// <summary>
    /// Background of messagebox
    /// </summary>
    public IBrush? Background { get; set; }

    /// <summary>
    /// Window position on screen, switches startup location to manual
    /// </summary>
    public PixelPoint? Position { get; set; }

    /// <summary>
    /// Style classes added to messagebox view
    /// </summary>
    public IEnumerable<string>? Classes { get; set; }

    /// <summary>
    /// Reading order of the messagebox content, such as right-to-left for Arabic or Hebrew.
    /// When null, a window reads left to right and a popup follows its owner.
    /// </summary>
    public FlowDirection? FlowDirection { get; set; }
}

public class HyperLinkParams
{
    /// <summary>
    ///  Hyperlink text
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Hyperlink callback
    /// </summary>
    public Action Action { get; set; }
}

public class InputParams
{
    /// <summary>
    /// Input label
    /// </summary>
    public string Label { get; set; }
    /// <summary>
    ///  Input default text
    /// </summary>
    public string DefaultValue { get; set; } = "";
    /// <summary>
    ///  Input multiline
    /// </summary>
    public bool Multiline { get; set; }
    /// <summary>
    /// Input is password
    /// </summary>
    public bool IsPassword { get; set; }
}