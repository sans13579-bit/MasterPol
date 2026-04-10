using System.Linq;
using System.Windows;

namespace MasterPol
{
    public partial class OrderHistoryWindow : Window
    {
        private MasterPol_SimpleEntities db = new MasterPol_SimpleEntities();

        public OrderHistoryWindow(int partnerID, string partnerName)
        {
            InitializeComponent();
            txtPartnerName.Text = $"История продаж: {partnerName}";
            LoadOrders(partnerID);
        }

        private void LoadOrders(int partnerID)
        {
            var orders = db.Orders
                .Where(o => o.PartnerID == partnerID)
                .Select(o => new
                {
                    o.OrderID,
                    ProductName = o.Products.ProductName,
                    o.Quantity,
                    o.SaleDate,
                    Prepayment = o.Prepayment ?? 0,
                    o.Status
                })
                .OrderByDescending(o => o.SaleDate)
                .ToList();

            dgOrders.ItemsSource = orders;

            if (orders.Count == 0)
            {
                MessageBox.Show("У данного партнёра нет продаж", "Информация",MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void dgOrders_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
    }
}