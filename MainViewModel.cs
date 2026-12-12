using System.Collections.ObjectModel;
using VeloDrive.Data;
using VeloDrive.Models;

namespace VeloDrive;

public sealed class MainViewModel
{
    public IShopRepository Repository { get; } = new SqlRepository();
    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<Product> VisibleProducts { get; } = new();
    public ObservableCollection<OrderRecord> Orders { get; } = new();

    public MainViewModel()
    {
        // Sample rows are shown until the ADO.NET repository returns database rows.
        Products.Add(new Product { Article="А112Т4", Name="Велосипед взрослый горный Slash Stream 27.5", Category="Велосипед взрослый горный", Manufacturer="Slash", Supplier="ВелоСтрана", Price=19775, Discount=30, Quantity=15, Description="Горный велосипед для поездок по пересеченной местности.", ImagePath=@"\Images\1.png" });
        Products.Add(new Product { Article="G843H5", Name="Велосипед взрослый горный Slash Stream 27.5", Category="Велосипед взрослый горный", Manufacturer="Slash", Supplier="ВелоСтрана", Price=19791, Discount=30, Quantity=9, Description="Дисковые механические тормоза.", ImagePath=@"\Images\2.png" });
        Products.Add(new Product { Article="D325D4", Name="Велосипед городской подростковый серый", Category="Велосипед городской подростковый", Manufacturer="Shimano", Supplier="ЯндексМаркет", Price=9919, Discount=5, Quantity=12, Description="Городской подростковый велосипед.", ImagePath=@"\Images\3.png" });
        Products.Add(new Product { Article="S432T5", Name="Велосипед Skill Bike 3051", Category="Велосипед городской взрослый", Manufacturer="Skill bike", Supplier="Скилс", Price=16442, Discount=15, Quantity=15, Description="21 скорость, стальная рама, колеса 29 дюймов.", ImagePath=@"\Images\4.png" });
        Products.Add(new Product { Article="F325D4", Name="Велосипед Skillbike 3052 складной", Category="Велосипед взрослый горный", Manufacturer="Skill bike", Supplier="Скилс", Price=17985, Discount=18, Quantity=50, Description="Складной горный велосипед.", ImagePath=@"\Images\5.png" });
        Products.Add(new Product { Article="G432G6", Name="Велосипед Skill Bike 3053 двухподвесный", Category="Велосипед взрослый горный", Manufacturer="Skill bike", Supplier="Скилс", Price=17621, Discount=20, Quantity=0, Description="Горный велосипед с передним и задним амортизаторами.", ImagePath=@"\Images\6.png" });
        Products.Add(new Product { Article="H542F5", Name="Велосипед MILANO M300", Category="Велосипед взрослый горный", Manufacturer="NEXT", Supplier="ПерспективаГрупп", Price=13509, Discount=4, Quantity=5, Description="Горный велосипед для взрослых.", ImagePath=@"\Images\7.png" });
        Products.Add(new Product { Article="C346F5", Name="Горный велосипед скоростной", Category="Велосипед детский горный", Manufacturer="Aero", Supplier="ПерспективаГрупп", Price=15212, Discount=5, Quantity=4, Description="Детский горный велосипед.", ImagePath=@"\Images\8.png" });
        Products.Add(new Product { Article="F256G6", Name="Велосипед Fizard 26 дюймов", Category="Велосипед детский горный", Manufacturer="Fizard", Supplier="ПерспективаГрупп", Price=15126, Discount=25, Quantity=3, Description="Велосипед для города и бездорожья.", ImagePath=@"\Images\9.png" });
        Products.Add(new Product { Article="J532V5", Name="Велосипед двухколесный детский 14 дюймов", Category="Велосипед детский городской", Manufacturer="kari", Supplier="kari", Price=6417, Discount=8, Quantity=6, Description="Детский велосипед со светящимися колесами." });
        foreach (var product in Products) VisibleProducts.Add(product);
        ApplyFilters("", AppRole.Administrator, "Без сортировки", "Все диапазоны");
    }

    public async Task LoadProductsAsync()
    {
        var rows = await Repository.GetProductsAsync();
        if (rows.Count == 0) return;
        Products.Clear();
        foreach (var row in rows) Products.Add(row);
        ApplyFilters("", AppRole.Administrator, "Без сортировки", "Все диапазоны");
    }

    public async Task LoadOrdersAsync()
    {
        var rows = await Repository.GetOrdersAsync();
        Orders.Clear();
        foreach (var row in rows) Orders.Add(row);
    }

    public void ApplyFilters(string search, AppRole role, string sort, string discountFilter)
    {
        IEnumerable<Product> query = Products;
        if (role is AppRole.Manager or AppRole.Administrator)
        {
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase) || p.Article.Contains(search, StringComparison.CurrentCultureIgnoreCase));
            query = discountFilter switch
            {
                "Без скидки" => query.Where(p => p.Discount == 0),
                "Скидка 0–11,99%" => query.Where(p => p.Discount > 0 && p.Discount < 12),
                "Скидка 12–18,99%" => query.Where(p => p.Discount >= 12 && p.Discount < 19),
                "Скидка 19% и более" => query.Where(p => p.Discount >= 19),
                _ => query
            };
            query = sort switch
            {
                "Название А–Я" => query.OrderBy(p => p.Name),
                "Цена по возрастанию" => query.OrderBy(p => p.Price),
                "Цена по убыванию" => query.OrderByDescending(p => p.Price),
                "Скидка по возрастанию" => query.OrderBy(p => p.Discount),
                "Скидка по убыванию" => query.OrderByDescending(p => p.Discount),
                "Остаток по возрастанию" => query.OrderBy(p => p.Quantity),
                "Остаток по убыванию" => query.OrderByDescending(p => p.Quantity),
                _ => query
            };
        }
        VisibleProducts.Clear();
        foreach (var product in query) VisibleProducts.Add(product);
    }
}
