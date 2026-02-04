using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia1125_mysql_edit_something.Models;
using Avalonia1125_mysql_edit_something.Views;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia1125_mysql_edit_something.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel()
    {
        DataBase.DataBaseService.Initialize();
    }

    [RelayCommand]
    public async void CreateProduct()
    {
        var win = new ProductEdit(new Product());
        // открытие окна в модальном виде!
        Window main = null;
        if (Application.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            main = desktop.MainWindow;
        await win.ShowDialog(main); // тут метод остановится, пока не закроется окно
    }

    [RelayCommand]
    public async void UpdateProduct()
    {
        // для примера тут new Product,
        // по факту берете объект из списка!!!
        var win = new ProductEdit(new Product { Id = 1, SupplierId = 1, CategoryId = 1});
        // открытие окна в модальном виде!
        Window main = null;
        if (Application.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            main = desktop.MainWindow;
        await win.ShowDialog(main); // тут метод остановится, пока не закроется окно
    }

}