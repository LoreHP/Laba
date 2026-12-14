using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace obuv.Entities;

public partial class Product
{
    public int Id { get; set; }

    public string SkuImage { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Composition { get; set; }

    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    public int SubcategoryId { get; set; }

    public int ManufacturerId { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();

    public virtual Subcategory Subcategory { get; set; } = null!;

    public int TotalStock => ProductSizes?.Sum(ps => ps.StockQuantity) ?? 0;

    public Bitmap? ImagePath
    {
        get
        {
            string baseDir = AppContext.BaseDirectory;
            string projectDir = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));

            string[] folders =
            {
                Path.Combine(projectDir, "Таблицы", "Images"),
                Path.Combine(baseDir, "Таблицы", "Images"),
                Path.Combine(projectDir, "import"),
                Path.Combine(baseDir, "import")
            };
            string[] extensions = { "", ".png", ".jpg", ".jpeg", ".webp" };

            if (!string.IsNullOrWhiteSpace(SkuImage))
            {
                string cleanName = Path.GetFileName(SkuImage.Trim());
                foreach (var folder in folders)
                {
                    foreach (var ext in extensions)
                    {
                        string candidate = Path.Combine(folder, cleanName + ext);
                        if (File.Exists(candidate))
                            return new Bitmap(candidate);
                    }
                }
            }

            foreach (var folder in folders)
            {
                string defaultImg = Path.Combine(folder, "picture.png");
                if (File.Exists(defaultImg))
                    return new Bitmap(defaultImg);
            }

            return null;
        }
    }

    public IBrush RowBackground
    {
        get
        {
            if (TotalStock <= 3)
                return SolidColorBrush.Parse("#ff8080");
            return SolidColorBrush.Parse("#FFFFFF");
        }
    }
}
