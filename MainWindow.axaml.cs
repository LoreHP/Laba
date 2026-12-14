using Avalonia.Controls;
using Avalonia.Interactivity;
using obuv.AllUserControl;

namespace obuv;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        App.MainWindow = this;
        UpdateHeader();
        MainContentControl.Content = new AuthUC();
    }

    public void UpdateHeader()
    {
        if (App.CurrentUser != null)
        {
            UserNameTextBlock.Text = $"{App.CurrentUser.LastName} {App.CurrentUser.FirstName}".Trim();
            LogoutButton.IsVisible = true;
            ProductsNavButton.IsVisible = true;

            string roleName = App.CurrentUser.Role?.RoleName ?? "";
            OrdersNavButton.IsVisible = roleName == "Администратор" || roleName == "Менеджер";
        }
        else
        {
            UserNameTextBlock.Text = "";
            LogoutButton.IsVisible = false;
            ProductsNavButton.IsVisible = false;
            OrdersNavButton.IsVisible = false;
        }
    }

    private void ProductsNavButton_OnClick(object? sender, RoutedEventArgs e)
    {
        MainContentControl.Content = new MainUC();
    }

    private void OrdersNavButton_OnClick(object? sender, RoutedEventArgs e)
    {
        MainContentControl.Content = new OrdersUC();
    }

    private void LogoutButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.CurrentUser = null;
        UpdateHeader();
        MainContentControl.Content = new AuthUC();
    }
}
