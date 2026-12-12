using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace Sovrant.Desktop.Controls;

/// <summary>
/// Phase 153 - a panel that slides in over the right edge of a screen (Web's <c>SideDrawer</c>). Put it in the same Grid cell
/// as the content it covers. Esc, the close button and a click on the dimmed area all run <see cref="CloseCommand"/>.
/// </summary>
public partial class SideDrawer : UserControl
{
    public static readonly StyledProperty<bool> IsOpenProperty = AvaloniaProperty.Register<SideDrawer, bool>(nameof(IsOpen));
    public static readonly StyledProperty<string?> TitleProperty = AvaloniaProperty.Register<SideDrawer, string?>(nameof(Title));
    public static readonly StyledProperty<string?> SubtitleProperty = AvaloniaProperty.Register<SideDrawer, string?>(nameof(Subtitle));
    public static readonly StyledProperty<string?> IconNameProperty = AvaloniaProperty.Register<SideDrawer, string?>(nameof(IconName));
    public static readonly StyledProperty<object?> BodyProperty = AvaloniaProperty.Register<SideDrawer, object?>(nameof(Body));
    public static readonly StyledProperty<object?> FooterProperty = AvaloniaProperty.Register<SideDrawer, object?>(nameof(Footer));
    public static readonly StyledProperty<double> DrawerWidthProperty = AvaloniaProperty.Register<SideDrawer, double>(nameof(DrawerWidth), 460);
    public static readonly StyledProperty<ICommand?> CloseCommandProperty = AvaloniaProperty.Register<SideDrawer, ICommand?>(nameof(CloseCommand));

    public SideDrawer()
    {
        InitializeComponent();
        this.FindControl<Border>("Scrim")!.PointerPressed += (_, _) => Close();
        this.FindControl<Button>("CloseButton")!.Click += (_, _) => Close();
        AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel | RoutingStrategies.Bubble);
    }

    public bool IsOpen { get => GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
    public string? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string? IconName { get => GetValue(IconNameProperty); set => SetValue(IconNameProperty, value); }
    public object? Body { get => GetValue(BodyProperty); set => SetValue(BodyProperty, value); }
    public object? Footer { get => GetValue(FooterProperty); set => SetValue(FooterProperty, value); }

    /// <summary>460 for a simple item; about 1040 for a rich one (Agents, Workflows, ...).</summary>
    public double DrawerWidth { get => GetValue(DrawerWidthProperty); set => SetValue(DrawerWidthProperty, value); }

    public ICommand? CloseCommand { get => GetValue(CloseCommandProperty); set => SetValue(CloseCommandProperty, value); }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentNullException.ThrowIfNull(change);
        base.OnPropertyChanged(change);
        // Take focus when opened so Esc reaches the drawer.
        if (change.Property == IsOpenProperty && IsOpen)
            Dispatcher.UIThread.Post(() => Focus(), DispatcherPriority.Background);
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape || !IsOpen) return;
        Close();
        e.Handled = true;
    }

    private void Close()
    {
        if (CloseCommand?.CanExecute(null) == true) CloseCommand.Execute(null);
        else IsOpen = false;
    }
}
