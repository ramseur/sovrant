using System.Collections;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Sovrant.Desktop.ViewModels;

namespace Sovrant.Desktop.Controls;

/// <summary>
/// Phase 153 - the card gallery every Knowledge, Agents and Admin screen uses (Web's <c>Gallery&lt;T&gt;</c>): header with a
/// count line and actions, search, category chips with counts, a responsive card grid, a pager and a side drawer for the
/// selected item. The screen supplies the cards (<see cref="CardTemplate"/>) and the drawer's body and footer.
/// </summary>
public partial class GalleryView : UserControl
{
    public static readonly StyledProperty<string?> TitleProperty = AvaloniaProperty.Register<GalleryView, string?>(nameof(Title));
    public static readonly StyledProperty<string?> SubtitleProperty = AvaloniaProperty.Register<GalleryView, string?>(nameof(Subtitle));
    public static readonly StyledProperty<object?> HeaderActionsProperty = AvaloniaProperty.Register<GalleryView, object?>(nameof(HeaderActions));
    public static readonly StyledProperty<ICommand?> RefreshCommandProperty = AvaloniaProperty.Register<GalleryView, ICommand?>(nameof(RefreshCommand));
    public static readonly StyledProperty<string> SearchTextProperty =
        AvaloniaProperty.Register<GalleryView, string>(nameof(SearchText), string.Empty, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    public static readonly StyledProperty<string?> SearchPlaceholderProperty = AvaloniaProperty.Register<GalleryView, string?>(nameof(SearchPlaceholder), "Search…");
    public static readonly StyledProperty<IEnumerable?> ChipsProperty = AvaloniaProperty.Register<GalleryView, IEnumerable?>(nameof(Chips));
    public static readonly StyledProperty<ICommand?> ChipCommandProperty = AvaloniaProperty.Register<GalleryView, ICommand?>(nameof(ChipCommand));
    public static readonly StyledProperty<IEnumerable?> ItemsProperty = AvaloniaProperty.Register<GalleryView, IEnumerable?>(nameof(Items));
    public static readonly StyledProperty<IDataTemplate?> CardTemplateProperty = AvaloniaProperty.Register<GalleryView, IDataTemplate?>(nameof(CardTemplate));
    public static readonly StyledProperty<double> MinCardWidthProperty = AvaloniaProperty.Register<GalleryView, double>(nameof(MinCardWidth), 280);
    public static readonly StyledProperty<GalleryPaging?> PagingProperty = AvaloniaProperty.Register<GalleryView, GalleryPaging?>(nameof(Paging));
    public static readonly StyledProperty<bool> IsEmptyProperty = AvaloniaProperty.Register<GalleryView, bool>(nameof(IsEmpty));
    public static readonly StyledProperty<string?> EmptyTextProperty = AvaloniaProperty.Register<GalleryView, string?>(nameof(EmptyText), "Nothing here yet");

    public static readonly StyledProperty<bool> IsDrawerOpenProperty = AvaloniaProperty.Register<GalleryView, bool>(nameof(IsDrawerOpen));
    public static readonly StyledProperty<string?> DrawerTitleProperty = AvaloniaProperty.Register<GalleryView, string?>(nameof(DrawerTitle));
    public static readonly StyledProperty<string?> DrawerSubtitleProperty = AvaloniaProperty.Register<GalleryView, string?>(nameof(DrawerSubtitle));
    public static readonly StyledProperty<string?> DrawerIconProperty = AvaloniaProperty.Register<GalleryView, string?>(nameof(DrawerIcon));
    public static readonly StyledProperty<object?> DrawerBodyProperty = AvaloniaProperty.Register<GalleryView, object?>(nameof(DrawerBody));
    public static readonly StyledProperty<object?> DrawerFooterProperty = AvaloniaProperty.Register<GalleryView, object?>(nameof(DrawerFooter));
    public static readonly StyledProperty<double> DrawerWidthProperty = AvaloniaProperty.Register<GalleryView, double>(nameof(DrawerWidth), 460);
    public static readonly StyledProperty<ICommand?> CloseDrawerCommandProperty = AvaloniaProperty.Register<GalleryView, ICommand?>(nameof(CloseDrawerCommand));

    public GalleryView() => InitializeComponent();

    public string? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public object? HeaderActions { get => GetValue(HeaderActionsProperty); set => SetValue(HeaderActionsProperty, value); }
    public ICommand? RefreshCommand { get => GetValue(RefreshCommandProperty); set => SetValue(RefreshCommandProperty, value); }
    public string SearchText { get => GetValue(SearchTextProperty); set => SetValue(SearchTextProperty, value); }
    public string? SearchPlaceholder { get => GetValue(SearchPlaceholderProperty); set => SetValue(SearchPlaceholderProperty, value); }
    public IEnumerable? Chips { get => GetValue(ChipsProperty); set => SetValue(ChipsProperty, value); }
    public ICommand? ChipCommand { get => GetValue(ChipCommandProperty); set => SetValue(ChipCommandProperty, value); }
    public IEnumerable? Items { get => GetValue(ItemsProperty); set => SetValue(ItemsProperty, value); }
    public IDataTemplate? CardTemplate { get => GetValue(CardTemplateProperty); set => SetValue(CardTemplateProperty, value); }
    public double MinCardWidth { get => GetValue(MinCardWidthProperty); set => SetValue(MinCardWidthProperty, value); }
    public GalleryPaging? Paging { get => GetValue(PagingProperty); set => SetValue(PagingProperty, value); }
    public bool IsEmpty { get => GetValue(IsEmptyProperty); set => SetValue(IsEmptyProperty, value); }
    public string? EmptyText { get => GetValue(EmptyTextProperty); set => SetValue(EmptyTextProperty, value); }

    public bool IsDrawerOpen { get => GetValue(IsDrawerOpenProperty); set => SetValue(IsDrawerOpenProperty, value); }
    public string? DrawerTitle { get => GetValue(DrawerTitleProperty); set => SetValue(DrawerTitleProperty, value); }
    public string? DrawerSubtitle { get => GetValue(DrawerSubtitleProperty); set => SetValue(DrawerSubtitleProperty, value); }
    public string? DrawerIcon { get => GetValue(DrawerIconProperty); set => SetValue(DrawerIconProperty, value); }
    public object? DrawerBody { get => GetValue(DrawerBodyProperty); set => SetValue(DrawerBodyProperty, value); }
    public object? DrawerFooter { get => GetValue(DrawerFooterProperty); set => SetValue(DrawerFooterProperty, value); }
    public double DrawerWidth { get => GetValue(DrawerWidthProperty); set => SetValue(DrawerWidthProperty, value); }
    public ICommand? CloseDrawerCommand { get => GetValue(CloseDrawerCommandProperty); set => SetValue(CloseDrawerCommandProperty, value); }
}
