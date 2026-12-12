using System.Windows;
using System.Windows.Controls;
using VeloDrive.Data;
using VeloDrive.Models;
using VeloDrive.Views;
namespace VeloDrive.Pages;
public partial class OrdersPage:Page
{
 private readonly MainViewModel _vm;private readonly IShopRepository _repository;
 public OrdersPage(MainViewModel vm,AppRole role){InitializeComponent();_vm=vm;_repository=vm.Repository;OrdersList.ItemsSource=vm.Orders;var admin=role==AppRole.Administrator;AddButton.Visibility=admin?Visibility.Visible:Visibility.Collapsed;EditButton.Visibility=admin?Visibility.Visible:Visibility.Collapsed;DeleteButton.Visibility=admin?Visibility.Visible:Visibility.Collapsed;}
 private async void Add_Click(object sender,RoutedEventArgs e){if(OrderEditor.Show(Window.GetWindow(this)!,null) is { } o){try{await _repository.AddOrderAsync(o);await _vm.LoadOrdersAsync();}catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);}}}
 private async void Edit_Click(object sender,RoutedEventArgs e){if(OrdersList.SelectedItem is OrderRecord o&&OrderEditor.Show(Window.GetWindow(this)!,o) is { } edited){try{await _repository.UpdateOrderAsync(edited);await _vm.LoadOrdersAsync();}catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);}}}
 private async void Delete_Click(object sender,RoutedEventArgs e){if(OrdersList.SelectedItem is OrderRecord o&&MessageBox.Show($"Удалить заказ №{o.OrderId}?","Подтверждение",MessageBoxButton.YesNo,MessageBoxImage.Question)==MessageBoxResult.Yes){try{await _repository.DeleteOrderAsync(o.OrderId);await _vm.LoadOrdersAsync();}catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);}}}
}
