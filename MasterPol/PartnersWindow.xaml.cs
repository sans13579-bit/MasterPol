using System;
using System.Linq;
using System.Windows;

namespace MasterPol
{
    public partial class PartnersWindow : Window
    {
        private MasterPol_SimpleEntities db = new MasterPol_SimpleEntities();

        public PartnersWindow()
        {
            InitializeComponent();
            LoadPartners();
        }

        public PartnersWindow(Users user) : this()
        {
            txtWelcome.Text = $"Добро пожаловать, {user.FullName} ({user.Role})";
        }

        private void LoadPartners()
        {
            var partners = db.Partners.OrderBy(p => p.PartnerName).ToList();
            dgPartners.ItemsSource = partners;
            
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            PartnerEditWindow editWindow = new PartnerEditWindow();
            if (editWindow.ShowDialog() == true)
            {
                var newPartner = new Partners
                {
                    PartnerName = editWindow.PartnerName,
                    DirectorName = editWindow.DirectorName,
                    Phone = editWindow.Phone,
                    Email = editWindow.Email,
                    Rating = editWindow.Rating
                };
                db.Partners.Add(newPartner);
                db.SaveChanges();
                LoadPartners();
                
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgPartners.SelectedItem == null)
            {
                MessageBox.Show("Выберите партнёра для редактирования", "Внимание",MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Partners selected = (Partners)dgPartners.SelectedItem;

            PartnerEditWindow editWindow = new PartnerEditWindow(selected.PartnerID, selected.PartnerName, selected.DirectorName, selected.Phone, selected.Email, selected.Rating);

            if (editWindow.ShowDialog() == true)
            {
                selected.PartnerName = editWindow.PartnerName;
                selected.DirectorName = editWindow.DirectorName;
                selected.Phone = editWindow.Phone;
                selected.Email = editWindow.Email;
                selected.Rating = editWindow.Rating;
                db.SaveChanges();
                LoadPartners();
                
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgPartners.SelectedItem == null)
            {
                MessageBox.Show("Выберите партнёра для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Partners selected = (Partners)dgPartners.SelectedItem;

            MessageBoxResult result = MessageBox.Show($"Удалить партнёра \"{selected.PartnerName}\"?","Подтверждение удаления",MessageBoxButton.YesNo,MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                db.Partners.Remove(selected);
                db.SaveChanges();
                LoadPartners();
                
            }
        }

        private void BtnHistory_Click(object sender, RoutedEventArgs e)
        {
            if (dgPartners.SelectedItem == null)
            {
                MessageBox.Show("Выберите партнёра для просмотра истории", "Внимание",MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Partners selected = (Partners)dgPartners.SelectedItem;
            OrderHistoryWindow historyWindow = new OrderHistoryWindow(selected.PartnerID, selected.PartnerName);
            historyWindow.Owner = this;
            historyWindow.ShowDialog();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void dgPartners_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
    }
}