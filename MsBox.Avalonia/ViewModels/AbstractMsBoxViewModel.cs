using System.ComponentModel;
using System.Runtime.CompilerServices;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

using MsBox.Avalonia.Base;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia.ViewModels.Commands;

namespace MsBox.Avalonia.ViewModels;

public abstract class AbstractMsBoxViewModel : INotifyPropertyChanged, IInput
{
    private ICopy _copy;

    protected void SetCopy(ICopy copy)
    {
        _copy = copy;
    }
    protected AbstractMsBoxViewModel(AbstractMessageBoxParams @params, Icon icon = Icon.None, Bitmap bitmap = null)
    {
        if (bitmap != null)
        {
            ImagePath = bitmap;
        }
        else if (icon != Icon.None)
        {
            ImagePath = new Bitmap(AssetLoader
                .Open(new Uri(
                    $" avares://MsBox.Avalonia/Assets/{icon.ToString().ToLowerInvariant()}.png")));
        }

        MinWidth = @params.MinWidth;
        MaxWidth = @params.MaxWidth;
        Width = @params.Width;
        MinHeight = @params.MinHeight;
        MaxHeight = @params.MaxHeight;
        Height = @params.Height;
        CanResize = @params.CanResize;
        FontFamily = @params.FontFamily;
        ContentTitle = @params.ContentTitle;
        ContentHeader = @params.ContentHeader;
        ContentMessage = @params.ContentMessage;
        Markdown = @params.Markdown;
        WindowIconPath = @params.WindowIcon;
        SizeToContent = @params.SizeToContent;
        LocationOfMyWindow = @params.WindowStartupLocation;
        WindowDecorations = @params.WindowDecorations;
        Topmost = @params.Topmost;
        CloseOnClickAway = @params.CloseOnClickAway;
        Background = @params.Background;
        Position = @params.Position;
        Classes = @params.Classes?.ToArray() ?? [];
        FlowDirection = @params.FlowDirection;

        if (@params.HyperLinkParams != null)
        {
            HyperLinkText = @params.HyperLinkParams.Text;
            HyperLinkCommand = new RelayCommand(_ => @params.HyperLinkParams.Action());
            IsHyperLinkVisible = true;
        }

        if (@params.InputParams != null)
        {
            InputLabel = @params.InputParams.Label;
            InputValue = @params.InputParams.DefaultValue;
            IsInputMultiline = @params.InputParams.Multiline;
            InputPasswordChar = @params.InputParams.IsPassword ? '*' : '\0';
            IsInputVisible = true;
        }
    }

    public bool CanResize { get; }
    public bool HasHeader => !string.IsNullOrEmpty(ContentHeader);
    public bool HasIcon => ImagePath is not null;
    public FontFamily FontFamily { get; }
    public string ContentTitle { get; }
    public string ContentHeader { get; }
    public string ContentMessage { get; set; }
    public bool Markdown { get; set; }
    public WindowIcon WindowIconPath { get; }
    public Bitmap ImagePath { get; }
    public double MinWidth { get; set; }
    public double MaxWidth { get; set; }
    public double Width { get; set; }

    public double MinHeight { get; set; }
    public double MaxHeight { get; set; }
    public double Height { get; set; }

    public WindowDecorations WindowDecorations { get; set; }
    public bool Topmost { get; set; }

    public SizeToContent SizeToContent { get; set; } = SizeToContent.Height;

    public WindowStartupLocation LocationOfMyWindow { get; }

    public event PropertyChangedEventHandler PropertyChanged;
    public bool CloseOnClickAway { get; private set; }
    public IBrush? Background { get; }
    public PixelPoint? Position { get; }
    public IReadOnlyList<string> Classes { get; }
    public FlowDirection? FlowDirection { get; }

    #region Hyperlink properties
    public abstract RelayCommand HyperLinkCommand { get; set; }
    public abstract string HyperLinkText { get; set; }

    public abstract bool IsHyperLinkVisible { get; set; }

    #endregion

    #region Input properties

    public abstract string InputLabel { get; set; }
    public abstract string InputValue { get; set; }
    public abstract bool IsInputMultiline { get; set; }
    public abstract char InputPasswordChar { get; set; }
    public abstract bool IsInputVisible { get; set; }

    #endregion

    public Task Copy()
    {
        return _copy.Copy();
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}