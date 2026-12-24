using System.Text;
using System.Windows;
using System.Windows.Controls; 
using System.Windows.Media; 

namespace final
{
    public partial class MainWindow : Window
    {
        private static readonly Brush HighlightBrush = new SolidColorBrush(Color.FromRgb(255, 250, 205));

        private List<OrderView> _allOrders = new ();
        private int? _selectedPartnerId;
        private string _searchText;
        private string _sortField;
        private bool _sortAsc = true;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += (_, _) => LoadData();
        }

        private void LoadData()
        {
            try
            {
                using var db = new SimrContext();

                cbZakaizchik.DisplayMemberPath = "PartnerName";
                cbZakaizchik.ItemsSource = db.Partners.OrderBy(p => p.PartnerName).ToList();

                _allOrders = db.Orders
                    .Select(o => new OrderView
                    {
                        OrderId = o.OrderId,
                        PartnerId = o.PartnerId,
                        PartnerName = o.Partner.PartnerName,
                        Adress = o.Partner.Adress ?? "",
                        Phone = o.Partner.Phone ?? "",
                        OrderDate = o.OrderDate,
                        TotalCost = o.TotalCost ?? 0f
                    }).ToList();
                ApplyView();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Oshbka " + ex.Message);
            }
        }
        public void ApplyView()
        {
            IEnumerable<OrderView> query = _allOrders;
            if(_selectedPartnerId.HasValue)
                query = query.Where(o => o.PartnerId == _selectedPartnerId.Value);

            var list = query.ToList();

            foreach( var o in _allOrders ) o.IsMatch = false;
            if (!string.IsNullOrWhiteSpace(_searchText))
                foreach(var o in list )
                    o.IsMatch = Matches(o, _searchText);

            list = _sortField switch
            {
                "Zakazchik" => Sort(list, o => o.PartnerName),
                "Date" => Sort(list, o => o.OrderDate),
                "Summ" => Sort(list, o => o.TotalCost),
                _ => list
            };

            dgOrder.ItemsSource = null;
            dgOrder.ItemsSource = list;

            txtTotalOrders.Text = $"Vsego zakazov: {list.Count}";
            txtTotalSumm.Text = $"Suuma zakazov: {list.Sum(o => (double)o.TotalCost):F0}";   

        }

        private List<OrderView> Sort<TKey>(List<OrderView> list, Func<OrderView, TKey> key) =>
            (_sortAsc ? list.OrderBy(key) : list.OrderByDescending(key)).ToList();

        private static bool Matches(OrderView o, string text) =>
            new[] { o.PartnerName, o.Adress, o.Phone }
                .Any(s => !string.IsNullOrEmpty(s) && s.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);

        private void btnFiltr_Click(object sender, RoutedEventArgs e)
        {
            _selectedPartnerId = (cbZakaizchik.SelectedItem as Partner)?.PartnerId;
            ApplyView();
        }

        private void btnALL_Click(object sender, RoutedEventArgs e)
        {
            _selectedPartnerId = null;
            cbZakaizchik.SelectedItem = -1;
            ApplyView();
        }
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            _searchText = tbSearch.Text;
            ApplyView();
        }
        private void SortRadio_Checked(object sender, RoutedEventArgs e)
        {
            var tag = (lstFields.SelectedItem as ListBoxItem)?.Tag as string;

            if(string.IsNullOrEmpty(tag))
            {
                rbAsc.IsChecked = rbDesc.IsChecked = false;
                _sortField = null;
                MessageBox.Show("Tiknie cho-to");
                ApplyView();
                return;
            }

            _sortField = tag;
            _sortAsc = rbAsc.IsChecked == true;
            ApplyView();
        }

        private void dgOrder_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var item = e.Row.Item as OrderView;
            e.Row.Background = item?.IsMatch == true ? HighlightBrush : Brushes.Transparent;
        }
    }
}