using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using VeloDrive.Models;

namespace VeloDrive.Views;

public sealed class ProductEditor : Window
{
    private readonly Product _model;
    private readonly bool _isNew;
    private readonly TextBox _article = new();
    private readonly TextBox _name = new();
    private readonly TextBox _category = new();
    private readonly TextBox _description = new();
    private readonly TextBox _manufacturer = new();
    private readonly TextBox _supplier = new();
    private readonly TextBox _price = new();
    private readonly TextBox _unit = new();
    private readonly TextBox _quantity = new();
    private readonly TextBox _discount = new();
    private readonly TextBox _image = new();
    private readonly Button _chooseImage = new() { Content="Выбрать фото...", Margin=new Thickness(0,4,0,0) };
    private readonly TextBlock _error = new() { Foreground=Brushes.Red, TextWrapping=TextWrapping.Wrap, Margin=new Thickness(0,5,0,0) };
    private ProductEditor(Product? product)
    {
        _isNew = product is null;
        _model = product is null ? new Product() : new Product { ProductId=product.ProductId, Article=product.Article, Name=product.Name, Category=product.Category, Description=product.Description, Manufacturer=product.Manufacturer, Supplier=product.Supplier, Price=product.Price, Unit=product.Unit, Quantity=product.Quantity, Discount=product.Discount, ImagePath=product.ImagePath };
        Title = product is null ? "Добавление товара" : "Редактирование товара";
        Width = 480; Height = 650; MinHeight = 600; WindowStartupLocation = WindowStartupLocation.CenterOwner; FontFamily = new FontFamily("Arial");
        var root = new DockPanel { Margin = new Thickness(12) };
        var buttons = new StackPanel { Orientation=Orientation.Horizontal, HorizontalAlignment=HorizontalAlignment.Right };
        var save = new Button { Content="Сохранить", Width=100, Margin=new Thickness(4) }; save.Click += (_,_) => Save();
        var cancel = new Button { Content="Отмена", Width=100, Margin=new Thickness(4) }; cancel.Click += (_,_) => { DialogResult=false; };
        buttons.Children.Add(save); buttons.Children.Add(cancel);
        var bottom = new StackPanel(); bottom.Children.Add(_error); bottom.Children.Add(buttons); DockPanel.SetDock(bottom,Dock.Bottom); root.Children.Add(bottom);
        var panel = new StackPanel();
        AddField(panel,"Артикул",_article); AddField(panel,"Наименование товара",_name); AddField(panel,"Категория",_category); AddField(panel,"Описание",_description,70); AddField(panel,"Производитель",_manufacturer); AddField(panel,"Поставщик",_supplier); AddField(panel,"Цена",_price); AddField(panel,"Единица измерения",_unit); AddField(panel,"Количество на складе",_quantity); AddField(panel,"Действующая скидка, %",_discount); AddField(panel,"Путь к изображению",_image);
        _chooseImage.Click += (_,_) => ChooseImage(); panel.Children.Add(_chooseImage);
        var scroll = new ScrollViewer { Content=panel, VerticalScrollBarVisibility=ScrollBarVisibility.Auto }; root.Children.Add(scroll); Content=root;
        _article.Text=_model.Article; _article.IsReadOnly=_isNew ? false : true; _name.Text=_model.Name; _category.Text=_model.Category; _description.Text=_model.Description; _manufacturer.Text=_model.Manufacturer; _supplier.Text=_model.Supplier; _price.Text=_model.Price.ToString(System.Globalization.CultureInfo.InvariantCulture); _unit.Text=_model.Unit; _quantity.Text=_model.Quantity.ToString(); _discount.Text=_model.Discount.ToString(System.Globalization.CultureInfo.InvariantCulture); _image.Text=_model.ImagePath ?? "";
    }
    private static void AddField(Panel panel,string title,TextBox box,double height=28){panel.Children.Add(new TextBlock{Text=title,Margin=new Thickness(0,5,0,2)});box.Height=height;box.TextWrapping=TextWrapping.Wrap;box.AcceptsReturn=height>30;panel.Children.Add(box);}
    private void ChooseImage()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog { Filter="Изображения|*.png;*.jpg;*.jpeg;*.bmp" };
        if(dialog.ShowDialog(this)!=true) return;
        try
        {
            var projectDirectory=System.IO.Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName ?? AppContext.BaseDirectory;
            var directory=System.IO.Path.Combine(projectDirectory,"Images");
            System.IO.Directory.CreateDirectory(directory);
            var fileName=System.IO.Path.GetFileNameWithoutExtension(dialog.FileName)+".png";
            var destination=System.IO.Path.Combine(directory,fileName);
            using var source=System.Drawing.Image.FromFile(dialog.FileName);
            using var bitmap=new System.Drawing.Bitmap(source);
            bitmap.Save(destination,System.Drawing.Imaging.ImageFormat.Png);
            _image.Text="\\Images\\"+fileName;
        }
        catch(Exception ex){_error.Text="Не удалось сохранить изображение: "+ex.Message;}
    }    private void Save(){if(string.IsNullOrWhiteSpace(_article.Text)||string.IsNullOrWhiteSpace(_name.Text)){_error.Text="Укажите артикул и наименование товара.";return;} if(!decimal.TryParse(_price.Text,System.Globalization.NumberStyles.Number,System.Globalization.CultureInfo.InvariantCulture,out var price)||price<0||!int.TryParse(_quantity.Text,out var quantity)||quantity<0||!decimal.TryParse(_discount.Text,System.Globalization.NumberStyles.Number,System.Globalization.CultureInfo.InvariantCulture,out var discount)||discount<0||discount>100){_error.Text="Проверьте цену, остаток и скидку: цена/остаток неотрицательные, скидка от 0 до 100%.";return;} _model.Article=_article.Text.Trim();_model.Name=_name.Text.Trim();_model.Category=_category.Text.Trim();_model.Description=_description.Text.Trim();_model.Manufacturer=_manufacturer.Text.Trim();_model.Supplier=_supplier.Text.Trim();_model.Price=price;_model.Unit=_unit.Text.Trim();_model.Quantity=quantity;_model.Discount=discount;_model.ImagePath=string.IsNullOrWhiteSpace(_image.Text)?null:_image.Text.Trim();DialogResult=true;}
    public static Product? Show(Window owner,Product? product){var w=new ProductEditor(product){Owner=owner};return w.ShowDialog()==true?w._model:null;}
}
