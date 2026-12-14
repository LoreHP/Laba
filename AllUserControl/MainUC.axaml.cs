using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using obuv.Entities;
using obuv.Models;

namespace obuv.AllUserControl;

public partial class MainUC : UserControl
{
    private List<Product> allProducts = new();
    public List<Product> ProductList { get; set; } = new();
    private Product? selectProduct;
    private bool _isLoaded = false;

    public MainUC()
    {
        InitializeComponent();
    }

    private void Control_OnLoaded(object? sender, RoutedEventArgs e)
    {
        DataContext = this;
        LoadManufacturersFilter();
        LoadProducts();
        _isLoaded = true;
        ApplyFilters();

        if (App.CurrentUser?.Role?.RoleName != "Администратор")
        {
            ButtonPanel.IsVisible = false;
        }
    }

    private void LoadProducts()
    {
        allProducts = Context.Connect.Products
            .Include(c => c.Category)
            .Include(c => c.Manufacturer)
            .Include(c => c.Subcategory)
            .Include(c => c.ProductSizes)
            .ToList();

        if (_isLoaded)
        {
            ApplyFilters();
        }
    }

    private void LoadManufacturersFilter()
    {
        var manufacturers = new List<Manufacturer>
        {
            new Manufacturer { Id = 0, Name = "Все производители" }
        };
        manufacturers.AddRange(Context.Connect.Manufacturers.ToList());

        ManufacturerFilterComboBox.ItemsSource = manufacturers;
        ManufacturerFilterComboBox.SelectedIndex = 0;
    }

    private void ApplyFilters()
    {
        if (!_isLoaded) return;

        var filtered = allProducts.AsEnumerable();

        string search = SearchTextBox.Text?.Trim().ToLower() ?? "";


        if (!string.IsNullOrEmpty(search))
        {
            filtered = filtered.Where(p =>
                (p.Title != null && p.Title.ToLower().Contains(search)) ||
                (p.Description != null && p.Description.ToLower().Contains(search)));
        }

        if (ManufacturerFilterComboBox.SelectedItem is Manufacturer selectedMan && selectedMan.Id != 0)
        {
            filtered = filtered.Where(p => p.ManufacturerId == selectedMan.Id);
        }

        filtered = SortComboBox.SelectedIndex switch
        {
            1 => filtered.OrderBy(p => p.Price),
            2 => filtered.OrderByDescending(p => p.Price),
            _ => filtered
        };

        ProductList = filtered.ToList();
        ProductListBox.ItemsSource = ProductList;
        CountTextBlock.Text = $"Показано {ProductList.Count} из {allProducts.Count}";


    }
        
    private void SearchTextBox_OnTextChanged(object? sender, TextChangedEventArgs e) => ApplyFilters();
    private void ManufacturerFilterComboBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e) => ApplyFilters();
    private void SortComboBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e) => ApplyFilters();

    private void ProductListBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        selectProduct = ProductListBox.SelectedItem as Product;
    }

    private void AddButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.MainWindow.MainContentControl.Content = new EditAddProductUC();
    }

    private void EditButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (selectProduct != null)
        {
            App.MainWindow.MainContentControl.Content = new EditAddProductUC(selectProduct);
        }
    }

    private void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (selectProduct == null) return;

        bool isInOrder = Context.Connect.OrderItems
            .Any(c => c.ProductId == selectProduct.Id);

        if (!isInOrder)
        {
            Context.Connect.Products.Remove(selectProduct);
            Context.Connect.SaveChanges();
            selectProduct = null;
            LoadProducts();
        }
    }
}