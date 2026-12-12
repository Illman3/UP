using System.Windows;
using System.Windows.Controls;
using VeloDrive.Models;
namespace VeloDrive.Pages;
public partial class LoginPage:Page
{
 public event Action<UserAccount>? Authenticated; public event Action? GuestRequested; private readonly Data.IShopRepository _repository;
 public LoginPage(Data.IShopRepository repository){InitializeComponent();_repository=repository;}
 private async void Login_Click(object sender,RoutedEventArgs e){MessageText.Text="";try{var user=await _repository.AuthenticateAsync(LoginBox.Text.Trim(),PasswordBox.Password);if(user is null){MessageText.Text="Неверный логин или пароль.";return;}Authenticated?.Invoke(user);}catch(NotImplementedException){MessageText.Text="Укажите строку подключения в Data/SqlRepository.cs.";}catch(Exception ex){MessageText.Text="Ошибка подключения: "+ex.Message;}}
 private void Guest_Click(object sender,RoutedEventArgs e)=>GuestRequested?.Invoke();
}
