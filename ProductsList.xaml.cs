using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp1.Models;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для ProductsList.xaml
    /// </summary>
    public partial class ProductsList : Window
    {
        private readonly TestExamDemContext db = new TestExamDemContext();
        public ProductsList()
        {
            InitializeComponent();
            LoadData();
            List<string> suppliers = db.Products.Select(p => p.Suppliers).Distinct().ToList();

            suppliers.Insert(0, "Все поставщики");

            suppliersСombo.ItemsSource = suppliers;
            suppliersСombo.SelectedIndex = 0;
            if(UserAutor.CurrentUser == null)
            {
                suppliersСombo.Visibility = Visibility.Hidden;
                searchText.Visibility = Visibility.Hidden;
                orderABSD.Visibility = Visibility.Hidden;
                orderBy.Visibility = Visibility.Hidden;
                addOrEditProduct.Visibility = Visibility.Hidden;
                fioUser.Content = "Гость";
            }
            else if(UserAutor.CurrentUser.Role == "Авторизированный клиент")
            {
                suppliersСombo.Visibility = Visibility.Hidden;
                searchText.Visibility = Visibility.Hidden;
                orderABSD.Visibility = Visibility.Hidden;
                orderBy.Visibility = Visibility.Hidden;
                addOrEditProduct.Visibility = Visibility.Hidden;
                string pat = "";
                if (UserAutor.CurrentUser.Patronomyc != null)
                {
                    pat = UserAutor.CurrentUser.Patronomyc.ToCharArray()[0] + ".";
                }
                fioUser.Content = $"{UserAutor.CurrentUser.LastName} {UserAutor.CurrentUser.FirstName.ToCharArray()[0]}. {pat}";
            }
            else
            {
                string pat = "";
                if (UserAutor.CurrentUser.Patronomyc != null)
                {
                    pat = UserAutor.CurrentUser.Patronomyc.ToCharArray()[0] + ".";
                }
                fioUser.Content = $"{UserAutor.CurrentUser.LastName} {UserAutor.CurrentUser.FirstName.ToCharArray()[0]}. {pat}";
            }

        }
        public void LoadData()
        {
            List<Product> listProduct = db.Products.ToList();
            foreach (var product in listProduct)
            {
                if (string.IsNullOrEmpty(product.Photo))
                {
                    {
                        string photo = "picture1.png";
                        product.Photo = $"../../Resources/{photo}";
                    }
                }
                else if (product.Photo != null)
                {
                    product.Photo = $"../../Resources/{product.Photo}";
                }
                
                    var price = db.Prices.FirstOrDefault(p => p.IdPrice == product.IdPrice);
                    product.priceProduct = Math.Round(price.Price1, 3);
                    if (product.Discount != 0)
                    {
                        if (product.Discount > 15)
                        {
                            product.BackGrid = "#2E8B57";
                        }
                        product.decoration = "Strikethrough";
                        product.foregrountPrice = "Red";
                        product.hiddenDiscountPrice = "Visible";
                        product.priceDiscount = Math.Round(price.Price1 - (price.Price1 * (product.Discount / 100m)), 3);
                    }
                    if (product.CountInWarehouse == 0)
                    {
                        product.BackGrid = "Blue";
                    }
                }
                listProducts.ItemsSource = listProduct;
            }

        private void searchText_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterProducts();
            //List<Product> prodList = new List<Product>();
            //if(searchText.Text.Length > 0)
            //{
            //    prodList = db.Products.Where(p => p.Manufacturer.Contains(searchText.Text) || p.Category.Contains(searchText.Text) || p.NameProduct.Contains(searchText.Text) || p.Unit.Contains(searchText.Text)).ToList();
            //    listProducts.ItemsSource = prodList;
            //}
            //else
            //{
            //    listProducts.ItemsSource = db.Products.ToList();
            //}
        }

        private void orderBy_Click(object sender, RoutedEventArgs e)
        {
            listProducts.ItemsSource = db.Products.ToList().OrderBy(p => p.CountInWarehouse);
        }

        private void orderABSD_Click(object sender, RoutedEventArgs e)
        {
            listProducts.ItemsSource = db.Products.ToList().OrderByDescending(p => p.CountInWarehouse);
        }

        private void backToLogin_Click(object sender, RoutedEventArgs e)
        {
            UserAutor.CurrentUser = null;
            new Login().Show();
            Close();
        }

        private void suppliersСombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterProducts();
            //string selected = suppliersСombo.SelectedItem as string;
            //if (selected != null)
            //{
            //    if (selected == "Все поставщики")
            //    {
            //        listProducts.ItemsSource = db.Products.ToList();
            //    }
            //    else
            //    {
            //        var product = db.Products.Where(p => p.Suppliers == suppliersСombo.SelectedValue as string).ToList();
            //        listProducts.ItemsSource = product;
            //    }
            //}
        }
        private void FilterProducts()
        {
            var products = db.Products.ToList();

            if (suppliersСombo.SelectedItem as string != "Все поставщики")
                products = products.Where(p => p.Suppliers == suppliersСombo.SelectedItem as string).ToList();

            if (!string.IsNullOrEmpty(searchText.Text))
                products = products.Where(p => p.Manufacturer.Contains(searchText.Text) || p.Category.Contains(searchText.Text) || p.NameProduct.Contains(searchText.Text) || p.Unit.Contains(searchText.Text)).ToList();

            listProducts.ItemsSource = products;
        }

        private void addOrEditProduct_Click(object sender, RoutedEventArgs e)
        {
            new AddOrEdit(0).Show();
            Close();
        }

        private void listProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}

