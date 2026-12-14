using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using obuv.Entities;
using obuv.Models;

namespace obuv.AllUserControl;

public partial class OrdersUC : UserControl
{
    public List<Order> OrdersList { get; set; } = new ();

    public OrdersUC()
    {
        AvaloniaXamlLoader.Load(this);
        LoadOrders();
        DataContext = this;
    }

    private void LoadOrders()
    {
        OrdersList = Context.Connect.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ToList();
        
    }
}
