using System.Windows;

namespace MasterPol
{
    public partial class PartnerEditWindow : Window
    {
        public string PartnerName { get; private set; }
        public string DirectorName { get; private set; }
        public string Phone { get; private set; }
        public string Email { get; private set; }
        public int Rating { get; private set; }

        public PartnerEditWindow()
        {
            InitializeComponent();
            Title = "Добавление партнёра - Мастер Пол";
            txtRating.Text = "5";
        }

        public PartnerEditWindow(int id, string name, string director, string phone, string email, int rating)
        {
            InitializeComponent();
            Title = "Редактирование партнёра - Мастер Пол";

            txtPartnerName.Text = name;
            txtDirectorName.Text = director;
            txtPhone.Text = phone;
            txtEmail.Text = email;
            txtRating.Text = rating.ToString();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPartnerName.Text))
            {
                MessageBox.Show("Введите наименование партнёра", "Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDirectorName.Text))
            {
                MessageBox.Show("Введите ФИО директора", "Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(txtRating.Text, out int rating) || rating < 1 || rating > 10)
            {
                MessageBox.Show("Рейтинг должен быть числом от 1 до 10", "Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            PartnerName = txtPartnerName.Text.Trim();
            DirectorName = txtDirectorName.Text.Trim();
            Phone = txtPhone.Text.Trim();
            Email = txtEmail.Text.Trim();
            Rating = rating;

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}