using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.Models;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class Login : Window
    {
        private readonly TestExamDemContext db = new TestExamDemContext();
        public Login()
        {
            InitializeComponent();
        }

        private void lofinAutor_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(loginUser.Text) || string.IsNullOrEmpty(passwordUser.Password.ToString()))
            {
                MessageBox.Show("Логин или пароль не могут быть пустыми!");
            }
            else
            {
                var user = db.Users.FirstOrDefault(u => u.Login == loginUser.Text && u.Password == passwordUser.Password.ToString());
                UserAutor.CurrentUser = user;
                new ProductsList().Show();
                Close();
            }
        }

        private void loginGuest_Click(object sender, RoutedEventArgs e)
        {
            UserAutor.CurrentUser = null;
            new ProductsList().Show();
            Close();
        }
    }
}