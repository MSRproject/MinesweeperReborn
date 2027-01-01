using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;

namespace MinesweeperReborn.Browser.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        MobileNavigation.StateChanged += UpdateNavigationBar;
        MobileNavigation.Initialize(ContentHost, new GameView(), CompactDialogHost);
        UpdateNavigationBar();
    }

    private void UpdateNavigationBar()
    {
        NavigationBar.IsVisible = MobileNavigation.HasPreviousView;
        CompactDialogOverlay.IsVisible = MobileNavigation.CurrentView?.IsCompactDialog == true;
        bool isDark = Application.Current?.ActualThemeVariant == ThemeVariant.Dark;
        Color background = isDark ? Color.Parse("#FF2B2B2B") : Color.Parse("#FFF5F5F5");
        NavigationBar.Background = new SolidColorBrush(background);
        CompactDialogSurface.Background = new SolidColorBrush(background);
        if (MobileNavigation.CurrentView is MobileView view)
        {
            PageTitle.Text = view.DisplayTitle;
            CompactDialogTitle.Text = view.DisplayTitle;
        }
    }

    private void Back_Click(object? sender, RoutedEventArgs e) => MobileNavigation.TryGoBack();

    private void CompactDialogBackdrop_PointerPressed(object? sender, PointerPressedEventArgs e) =>
        MobileNavigation.TryGoBack();
}
