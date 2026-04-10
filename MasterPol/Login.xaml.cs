using System;
using System.Linq;
using System.Windows;

namespace MasterPol
{
    public partial class Login : Window
    {
        private MasterPol_SimpleEntities db = new MasterPol_SimpleEntities();

        public Login()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txtError.Text = "Введите логин и пароль";
                txtError.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                var user = db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user != null)
                {
                    PartnersWindow partnersWindow = new PartnersWindow(user);
                    partnersWindow.Show();
                    this.Close();
                }
                else
                {
                    txtError.Text = "Неверный логин или пароль";
                    txtError.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}