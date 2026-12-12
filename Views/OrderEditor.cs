using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using VeloDrive.Models;

namespace VeloDrive.Views;

public sealed class OrderEditor : Window
{
    private readonly OrderRecord _order;
    private readonly TextBox _customerId=new(); private readonly TextBox _pickupId=new(); private readonly TextBox _date=new(); private readonly TextBox _delivery=new(); private readonly TextBox _code=new(); private readonly TextBox _items=new(); private readonly ComboBox _status=new();
    private OrderEditor(OrderRecord? order)
    {
        _order=order is null?new OrderRecord{OrderedAt=DateTime.Today,DeliveryAt=DateTime.Today.AddDays(1),Status="Новый"}:new OrderRecord{OrderId=order.OrderId,CustomerId=order.CustomerId,Customer=order.Customer,PickupPointId=order.PickupPointId,PickupPoint=order.PickupPoint,OrderedAt=order.OrderedAt,DeliveryAt=order.DeliveryAt,PickupCode=order.PickupCode,OrderStatusId=order.OrderStatusId,Status=order.Status,ItemsText=order.ItemsText};
        Title=order is null?"Добавление заказа":"Редактирование заказа";Width=460;Height=520;WindowStartupLocation=WindowStartupLocation.CenterOwner;FontFamily=new FontFamily("Arial");
        var root=new DockPanel{Margin=new Thickness(12)};var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};var save=new Button{Content="Сохранить",Margin=new Thickness(4),Width=100};save.Click+=(_,_)=>Save();var cancel=new Button{Content="Отмена",Margin=new Thickness(4),Width=100};cancel.Click+=(_,_)=>DialogResult=false;buttons.Children.Add(save);buttons.Children.Add(cancel);DockPanel.SetDock(buttons,Dock.Bottom);root.Children.Add(buttons);
        var panel=new StackPanel();Field(panel,"ID клиента",_customerId);Field(panel,"ID пункта выдачи",_pickupId);Field(panel,"Дата заказа (ДД.ММ.ГГГГ)",_date);Field(panel,"Дата доставки (ДД.ММ.ГГГГ)",_delivery);panel.Children.Add(new TextBlock{Text="Статус заказа",Margin=new Thickness(0,5,0,2)});_status.Items.Add("Новый");_status.Items.Add("Завершен");panel.Children.Add(_status);Field(panel,"Код получения",_code);Field(panel,"Состав заказа (артикул, количество; через точку с запятой)",_items,65);root.Children.Add(new ScrollViewer{Content=panel});Content=root;
        _customerId.Text=_order.CustomerId==0?"":_order.CustomerId.ToString();_pickupId.Text=_order.PickupPointId==0?"":_order.PickupPointId.ToString();_date.Text=_order.OrderedAt.ToString("dd.MM.yyyy");_delivery.Text=_order.DeliveryAt.ToString("dd.MM.yyyy");_code.Text=_order.PickupCode;_items.Text=_order.ItemsText;_status.SelectedItem=_order.Status;
    }
    private static void Field(Panel panel,string title,TextBox box,double height=28){panel.Children.Add(new TextBlock{Text=title,Margin=new Thickness(0,5,0,2)});box.Height=height;box.AcceptsReturn=height>30;box.TextWrapping=TextWrapping.Wrap;panel.Children.Add(box);}
    private void Save(){if(!int.TryParse(_customerId.Text,out var customer)||customer<=0||!int.TryParse(_pickupId.Text,out var pickup)||pickup<=0||!DateTime.TryParseExact(_date.Text,"dd.MM.yyyy",null,System.Globalization.DateTimeStyles.None,out var date)||!DateTime.TryParseExact(_delivery.Text,"dd.MM.yyyy",null,System.Globalization.DateTimeStyles.None,out var delivery)||delivery<date){MessageBox.Show("Проверьте ID клиента, ID пункта выдачи и даты. Доставка должна быть не раньше даты заказа.",Title,MessageBoxButton.OK,MessageBoxImage.Warning);return;} _order.CustomerId=customer;_order.PickupPointId=pickup;_order.OrderedAt=date;_order.DeliveryAt=delivery;_order.Status=_status.SelectedItem?.ToString()??"Новый";_order.PickupCode=_code.Text.Trim();_order.ItemsText=_items.Text.Trim();DialogResult=true;}
    public static OrderRecord? Show(Window owner,OrderRecord? order){var w=new OrderEditor(order){Owner=owner};return w.ShowDialog()==true?w._order:null;}
}
