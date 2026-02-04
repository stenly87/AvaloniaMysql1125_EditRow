using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia1125_mysql_edit_something.Models;
using Avalonia1125_mysql_edit_something.ViewModels;

namespace Avalonia1125_mysql_edit_something.Views;

public partial class ProductEdit : Window
{
    public ProductEdit(Product product)
    {
        InitializeComponent();
        var vm = DataContext as ProductEditViewModel;
        if (vm != null)
            vm.SetProduct(product);
        vm.SetClose(Close);
    }
}