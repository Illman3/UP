using System.Windows;
using VeloDrive.Models;
using VeloDrive.Pages;
namespace VeloDrive;
public partial class MainWindow:Window
{
 private readonly MainViewModel _vm=new();private AppRole _role=AppRole.Guest;
 public MainWindow(){InitializeComponent();MainFrame.Navigate(CreateLoginPage());StatusLabel.Text="Подключение к базе настройте в Data/SqlRepository.cs.";}
 private LoginPage CreateLoginPage(){var page=new LoginPage(_vm.Repository);page.Authenticated+=user=>Enter(user.Role,user.FullName);page.GuestRequested+=()=>Enter(AppRole.Guest,"Гость");return page;}
 private async void Enter(AppRole role,string name){_role=role;UserLabel.Text=$"{name} ({RoleNames.Get(role)})";LogoutButton.Visibility=Visibility.Visible;Navigation.Visibility=Visibility.Visible;OrdersButton.Visibility=role is AppRole.Manager or AppRole.Administrator?Visibility.Visible:Visibility.Collapsed;MainFrame.Navigate(new ProductsPage(_vm,role));try{await _vm.LoadProductsAsync();await _vm.LoadOrdersAsync();}catch(NotImplementedException){StatusLabel.Text="База не подключена. Отображаются демонстрационные велосипеды.";}catch(Exception ex){StatusLabel.Text="Ошибка загрузки данных: "+ex.Message;}}
 private void Products_Click(object sender,RoutedEventArgs e)=>MainFrame.Navigate(new ProductsPage(_vm,_role));
 private void Orders_Click(object sender,RoutedEventArgs e)=>MainFrame.Navigate(new OrdersPage(_vm,_role));
 private void Logout_Click(object sender,RoutedEventArgs e){_role=AppRole.Guest;UserLabel.Text="";LogoutButton.Visibility=Visibility.Collapsed;Navigation.Visibility=Visibility.Collapsed;OrdersButton.Visibility=Visibility.Collapsed;MainFrame.Navigate(CreateLoginPage());}
}
