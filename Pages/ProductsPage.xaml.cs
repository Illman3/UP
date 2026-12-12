using System.Windows;
using System.Windows.Controls;
using VeloDrive.Data;
using VeloDrive.Models;
using VeloDrive.Views;
namespace VeloDrive.Pages;
public partial class ProductsPage:Page
{
 private readonly MainViewModel _vm;private readonly IShopRepository _repository;private readonly AppRole _role;
 public ProductsPage(MainViewModel vm,AppRole role){InitializeComponent();_vm=vm;_repository=vm.Repository;_role=role;ProductsList.ItemsSource=vm.VisibleProducts;var elevated=role is AppRole.Manager or AppRole.Administrator;SearchBox.IsEnabled=elevated;SortBox.IsEnabled=elevated;DiscountBox.IsEnabled=elevated;var admin=role==AppRole.Administrator;AddButton.Visibility=admin?Visibility.Visible:Visibility.Collapsed;EditButton.Visibility=admin?Visibility.Visible:Visibility.Collapsed;DeleteButton.Visibility=admin?Visibility.Visible:Visibility.Collapsed;}
 private void FilterChanged(object sender,RoutedEventArgs e)=>Apply();private void FilterChanged(object sender,SelectionChangedEventArgs e)=>Apply();private void Apply()=>_vm.ApplyFilters(SearchBox.Text,_role,Text(SortBox),Text(DiscountBox));private static string Text(ComboBox c)=>(c.SelectedItem as ComboBoxItem)?.Content?.ToString()??"";
 private async void Add_Click(object sender,RoutedEventArgs e){if(ProductEditor.Show(Window.GetWindow(this)!,null) is { } p){try{await _repository.AddProductAsync(p);await _vm.LoadProductsAsync();Apply();}catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);}}}
 private async void Edit_Click(object sender,RoutedEventArgs e){if(ProductsList.SelectedItem is Product p&&ProductEditor.Show(Window.GetWindow(this)!,p) is { } edited){try{await _repository.UpdateProductAsync(edited);await _vm.LoadProductsAsync();Apply();}catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);}}}
 private async void Delete_Click(object sender,RoutedEventArgs e){if(ProductsList.SelectedItem is Product p&&MessageBox.Show($"Удалить товар «{p.Name}»?","Подтверждение",MessageBoxButton.YesNo,MessageBoxImage.Question)==MessageBoxResult.Yes){try{await _repository.DeleteProductAsync(p.ProductId);await _vm.LoadProductsAsync();Apply();}catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);}}}
 private void SelectionChanged(object sender,SelectionChangedEventArgs e){}
}
