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
    /// Логика взаимодействия для AddOrEdit.xaml
    /// </summary>
    public partial class AddOrEdit : Window
    {
        private readonly TestExamDemContext db = new TestExamDemContext();
        string proc = "";
        public AddOrEdit(int Process)
        {
            InitializeComponent();
            LoadData();
            if(Process == 0)
            {
                proc = "Добавление";
                addOrEditButton.Content = "Добавить";
                Title = "Добавление";
            }
            else
            {
                proc = "Редактирование";
                addOrEditButton.Content = "Сохранить";
                Title = "Редактирование";
            }
            var suplerItem = db.Products.Select(p => p.Suppliers).Distinct().ToList();
            supplierBox.ItemsSource = suplerItem;
            var manItem = db.Products.Select(p => p.Manufacturer).Distinct().ToList();
            manufacturerBox.ItemsSource = manItem;
        }
        public void LoadData()
        {
            if (proc == "Добавление")
            {

            }
            else
            {

            }
        }


        private void BackToList_Click(object sender, RoutedEventArgs e)
        {
            new ProductsList().Show();
            Close();
        }

        private void addOrEditButton_Click(object sender, RoutedEventArgs e)
        {
            if (articulBox.Text == null || nameBox.Text == null || unitBox.Text == null || priceBox.Text == null || supplierBox.SelectedValue as string == null || manufacturerBox.SelectedValue as string == null || categoryBox.Text == null || discountBox.Text == null || countBox.Text == null || descriptionBox.Text == null)
            {
                MessageBox.Show("Заполните все поля, чтобы добавить продукт!");
            }
            else
            {
                decimal pricess;
                if (!decimal.TryParse(priceBox.Text, out pricess))
                {
                    MessageBox.Show("Цена должна быть числовым значением!");
                }
                else if(pricess <= 0)
                {
                    MessageBox.Show("Цена должна быть больше 0!");
                }
                else 
                {
                    int idprice = db.Prices.Max(pr => pr.IdPrice) + 1;
                    Price itemsss = new Price { IdPrice = idprice, Price1 = pricess };
                    Product item = new Product {IdProduct = db.Products.Max(p => p.IdProduct) + 1, Articul = articulBox.Text, NameProduct = nameBox.Text, Unit = unitBox.Text, IdPrice = idprice, Suppliers = supplierBox.SelectedValue as string, Manufacturer = manufacturerBox.SelectedValue as string, Category = categoryBox.Text, Discount = int.Parse(discountBox.Text), CountInWarehouse = int.Parse(countBox.Text), Description = descriptionBox.Text};
                    db.Prices.Add(itemsss);
                    db.Products.Add(item);
                    db.SaveChanges();
                    MessageBox.Show("Продукт успешно добавлен!");
                    new ProductsList().Show();
                    Close();
                }
            }
        }
    }
}
