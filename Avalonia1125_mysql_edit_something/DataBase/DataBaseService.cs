using System;
using System.Collections.Generic;
using Avalonia1125_mysql_edit_something.Models;
using MySqlConnector;

namespace Avalonia1125_mysql_edit_something.DataBase;

public static class DataBaseService
{
    static MySqlConnection connection;

    public static void Initialize()
    {
        connection =
            new MySqlConnection("server=192.168.200.13;userid=student;password=student;database=1135_start_2025");
    }

    public static bool ProductInsert(Product product)
    {
        string sql = "insert into `products` values (0, @title, @price, '', @cat_id, @sup_id, @count)";
        bool result = false;
        try
        {
            connection.Open();
            var mc = new MySqlCommand(sql, connection);
            mc.Parameters.AddWithValue("@title", product.Title);
            mc.Parameters.AddWithValue("@price", product.Price);
            mc.Parameters.AddWithValue("@cat_id", product.CategoryId);
            mc.Parameters.AddWithValue("@sup_id", product.SupplierId);
            mc.Parameters.AddWithValue("@count", product.Count);
            int rows = mc.ExecuteNonQuery();
            connection.Close();
            result = rows > 0;
        }
        catch (Exception e)
        {
        }

        return result;
    }

    public static bool ProductUpdate(Product product)
    {
        string sql =
            "update `products` set `title`= @title, `price` =@price, `category_id` = @cat_id,`supplier_id` = @sup_id,`count`= @count where `id` = " +
            product.Id;
        bool result = false;
        try
        {
            connection.Open();
            var mc = new MySqlCommand(sql, connection);
            mc.Parameters.AddWithValue("@title", product.Title);
            mc.Parameters.AddWithValue("@price", product.Price);
            mc.Parameters.AddWithValue("@cat_id", product.CategoryId);
            mc.Parameters.AddWithValue("@sup_id", product.SupplierId);
            mc.Parameters.AddWithValue("@count", product.Count);
            int rows = mc.ExecuteNonQuery();
            connection.Close();
            result = rows > 0;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        return result;
    }

    public static List<Supplier> GetAllSuppliers()
    {
        string sql = "select * from `suppliers`";
        List<Supplier> suppliers = new List<Supplier>();
        try
        {
            connection.Open();
            var mc =  new MySqlCommand(sql, connection);
            var reader = mc.ExecuteReader();
            while (reader.Read())
            {
                Supplier supplier = new Supplier
                {
                    Id = reader.GetInt32("id"),
                    Title = reader.GetString("title"),
                    Address = reader.GetString("address"),
                    Phone = reader.GetString("phone"),
                };
                suppliers.Add(supplier);
            }
            connection.Close();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        return suppliers;
    }
    
    public static List<Category> GetAllCategories()
    {
        string sql = "select * from `categories`";
        List<Category> categories = new List<Category>();
        try
        {
            connection.Open();
            var mc =  new MySqlCommand(sql, connection);
            var reader = mc.ExecuteReader();
            while (reader.Read())
            {
                Category category = new Category
                {
                    Id = reader.GetInt32("id"),
                    Title = reader.GetString("title")
                };
                categories.Add(category);
            }
            connection.Close();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        return categories;
    }
}