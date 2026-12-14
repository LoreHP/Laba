using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using Microsoft.EntityFrameworkCore;
using obuv.Entities;
using obuv.Models;

namespace obuv.AllUserControl;

public partial class EditAddProductUC : UserControl
{
    public Product _product { get; set; }
    public List<Category> categories { get; set; } = new();
    public List<Subcategory> subcategories { get; set; } = new();
    public List<Manufacturer> manufacturers { get; set; } = new();

    public EditAddProductUC()
    {
        InitializeComponent();
        _product = new Product { SkuImage = "picture.png" };
        LoadLists();
        DataContext = this;
        UpdateImagePreview();
    }

    public EditAddProductUC(Product product)
    {
        InitializeComponent();
        _product = product;
        LoadLists();
        DataContext = this;
        UpdateImagePreview();
    }

    private void LoadLists()
    {
        categories = Context.Connect.Categories.ToList();
        subcategories = Context.Connect.Subcategories.ToList();
        manufacturers = Context.Connect.Manufacturers.ToList();
    }

    private void UpdateImagePreview()
    {
        ProductImage.Source = _product.ImagePath;
    }

    private async void SelectImageButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите изображение товара",
            AllowMultiple = false,
            FileTypeFilter = new[] { FilePickerFileTypes.ImageAll }
        });

        var selectedFile = files.FirstOrDefault();
        if (selectedFile != null)
        {
            string sourcePath = selectedFile.Path.LocalPath;
            string fileName = Path.GetFileName(sourcePath);
            string projectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
            string destFolder = Path.Combine(projectDir, "Таблицы", "Images");

            Directory.CreateDirectory(destFolder);
            string destPath = Path.Combine(destFolder, fileName);

            if (!string.Equals(sourcePath, destPath, StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(sourcePath, destPath, true);
            }

            _product.SkuImage = fileName;
            UpdateImagePreview();
        }
    }

    private void OkButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_product.Title) ||
            _product.Price <= 0 ||
            _product.Manufacturer == null ||
            _product.Category == null ||
            _product.Subcategory == null)
        {
            ErrorTextBlock.Text = "Заполните обязательные поля правильно";
            ErrorTextBlock.IsVisible = true;
            return;
        }

        _product.ManufacturerId = _product.Manufacturer.Id;
        _product.CategoryId = _product.Category.Id;
        _product.SubcategoryId = _product.Subcategory.Id;

        if (_product.Id == 0)
        {
            Context.Connect.Products.Add(_product);
        }
        Context.Connect.SaveChanges();
        App.MainWindow.MainContentControl.Content = new MainUC();
    }
    private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_product.Id != 0)
        {
            Context.Connect.Entry(_product).State = EntityState.Unchanged;
        }
        App.MainWindow.MainContentControl.Content = new MainUC();
    }
}