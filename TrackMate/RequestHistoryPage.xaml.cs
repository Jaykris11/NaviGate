using TrackMate.Models;

namespace TrackMate
{
    public partial class RequestHistoryPage : ContentPage
    {
        private readonly FirebaseService _service;
        private readonly string _studentEmail;
        private List<HistoryItem> _allItems = new List<HistoryItem>();

        public RequestHistoryPage(string email)
        {
            InitializeComponent();
            _studentEmail = email;
            _service = new FirebaseService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadData();
        }

        private async Task LoadData()
        {
            try
            {
                // 1. Fetch All
                var slips = await _service.GetAdmissionSlipsAsync(_studentEmail);
                var gatePasses = await _service.GetGatePassesAsync(_studentEmail);
                var exitPasses = await _service.GetExitPassesAsync(_studentEmail);

                _allItems.Clear();

                // 2. Combine
                foreach (var s in slips) _allItems.Add(new HistoryItem { Title = "Admission Slip", Subtitle = s.Reason, Date = s.RequestDate, Status = s.Status, Icon = "📄" });
                foreach (var g in gatePasses) _allItems.Add(new HistoryItem { Title = "Gate Pass", Subtitle = g.ItemsToBring, Date = g.RequestDate, Status = g.Status, Icon = "📦" });
                foreach (var e in exitPasses) _allItems.Add(new HistoryItem { Title = "Exit Pass", Subtitle = e.ReasonCategory, Date = e.RequestDate, Status = e.Status, Icon = "🚪" });

                // 3. Sort & Display
                _allItems = _allItems.OrderByDescending(x => x.Date).ToList();
                HistoryList.ItemsSource = _allItems;
            }
            catch { }
        }

        private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();

        // --- FILTERS ---
        private void OnFilterAllClicked(object sender, EventArgs e) => HistoryList.ItemsSource = _allItems;

        private void OnFilterPendingClicked(object sender, EventArgs e)
        {
            HistoryList.ItemsSource = _allItems.Where(x => x.Status == "Pending").ToList();
        }

        private void OnFilterApprovedClicked(object sender, EventArgs e)
        {
            HistoryList.ItemsSource = _allItems.Where(x => x.Status == "Approved").ToList();
        }
    }

    public class HistoryItem
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public string Icon { get; set; }
    }
}