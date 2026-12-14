using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using obuv.Entities;
using obuv.Models;

namespace obuv.AllUserControl;

public partial class AuthUC : UserControl
{
    public AuthUC()
    {
        InitializeComponent();
    }

    private void LoginButton_OnClick(object? sender, RoutedEventArgs e)
    {
        string login = LoginTextBox.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(login))
        {
            ErrorTextBlock.Text = "Введите логин";
            ErrorTextBlock.IsVisible = true;
            return;
        }

        User? loginUser = Context.Connect.Users
            .Include(u => u.Role)
            .FirstOrDefault(c => c.Login == login);

        if (loginUser != null)
        {
            ErrorTextBlock.IsVisible = false;
            App.CurrentUser = loginUser;
            App.MainWindow.UpdateHeader();
            App.MainWindow.MainContentControl.Content = new MainUC();
        }
        else
        {
            ErrorTextBlock.Text = "Пользователь с таким логином не найден";
            ErrorTextBlock.IsVisible = true;
        }
    }

    private void GuestButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.CurrentUser = new User 
        { 
            FirstName = "Гость", 
            LastName = "", 
            Role = new Role { RoleName = "Гость" } 
        };
        App.MainWindow.UpdateHeader();
        App.MainWindow.MainContentControl.Content = new MainUC();
    }
}
