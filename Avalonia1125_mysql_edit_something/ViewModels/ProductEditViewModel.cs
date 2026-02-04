using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia1125_mysql_edit_something.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia1125_mysql_edit_something.ViewModels;

public partial class ProductEditViewModel : ViewModelBase
{
    [ObservableProperty]
    private Product _product;
    [ObservableProperty]
    ObservableCollection<Category> _categories;
    [ObservableProperty]
    ObservableCollection<Supplier> _suppliers;
    [ObservableProperty]
    Category _selectedCategory;
    [ObservableProperty]
    Supplier _selectedSupplier;

    public ProductEditViewModel()
    {
        Suppliers = new ObservableCollection<Supplier>(DataBase.DataBaseService.GetAllSuppliers());
        Categories = new ObservableCollection<Category>(DataBase.DataBaseService.GetAllCategories());
    }

    public void SetProduct(Product product)
    {
        Product = product;

        SelectedCategory = Categories.FirstOrDefault(s => s.Id == product.CategoryId);
        SelectedSupplier = Suppliers.FirstOrDefault(s=>s.Id == product.SupplierId);
    }

    [RelayCommand]
    public void Save()
    {
        if (SelectedCategory == null || SelectedSupplier == null)
            return;
        
        Product.CategoryId = SelectedCategory.Id;
        Product.SupplierId = SelectedSupplier.Id;
        
        if (Product.Id == 0)
            DataBase.DataBaseService.ProductInsert(Product);
        else
            DataBase.DataBaseService.ProductUpdate(Product);
        close();
    }

    private Action close;
    public void SetClose(Action close)
    {
        this.close = close;
    }
}