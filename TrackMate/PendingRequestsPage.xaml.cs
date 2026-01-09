using TrackMate.Models;

namespace TrackMate
{
    public partial class PendingRequestsPage : ContentPage
    {
        private readonly FirebaseService _service;

        // Master list of all pending items (we filter from this)
        private List<PendingItem> _allPendingItems = new List<PendingItem>();

        public PendingRequestsPage()
        {
            InitializeComponent();
            _service = new FirebaseService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadPendingRequests();
        }

        private async Task LoadPendingRequests()
        {
            try
            {
                // Removed Admission Slip fetch
                var gatePasses = await _service.GetGatePassesAsync(null);
                var exitPasses = await _service.GetExitPassesAsync(null);

                _allPendingItems.Clear();

                // Only Gate and Exit Passes
                foreach (var g in gatePasses)
                {
                    if (g.Status == "Pending")
                        _allPendingItems.Add(new PendingItem { Key = g.Key, Type = "GatePass", Title = "Gate Pass", Subtitle = g.ItemsToBring, StudentEmail = g.StudentEmail, Date = g.RequestDate });
                }

                foreach (var e in exitPasses)
                {
                    if (e.Status == "Pending")
                        _allPendingItems.Add(new PendingItem { Key = e.Key, Type = "ExitPass", Title = "Exit Pass", Subtitle = e.ReasonCategory, StudentEmail = e.StudentEmail, Date = e.RequestDate });
                }

                // Sort by Newest
                _allPendingItems = _allPendingItems.OrderByDescending(x => x.Date).ToList();

                UpdateUI(_allPendingItems);
                UpdateStats();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Could not load data.", "OK");
            }
        }

        // --- STATS LOGIC ---
        private void UpdateStats()
        {
            LblTotal.Text = _allPendingItems.Count.ToString();
            // Removed LblAdmission
            LblGate.Text = _allPendingItems.Count(x => x.Type == "GatePass").ToString();
            LblExit.Text = _allPendingItems.Count(x => x.Type == "ExitPass").ToString();
        }

        private void UpdateUI(List<PendingItem> items)
        {
            PendingList.ItemsSource = items;
        }

        // --- FILTER BUTTONS ---
        private void OnFilterAll(object sender, EventArgs e) => UpdateUI(_allPendingItems);
        // Removed OnFilterAdmission
        private void OnFilterGate(object sender, EventArgs e) => UpdateUI(_allPendingItems.Where(x => x.Type == "GatePass").ToList());
        private void OnFilterExit(object sender, EventArgs e) => UpdateUI(_allPendingItems.Where(x => x.Type == "ExitPass").ToList());

        // --- APPROVAL ACTIONS ---
        private async void OnApproveClicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var item = (PendingItem)btn.CommandParameter;
            if (await _service.UpdateStatusAsync(item.Type, item.Key, "Approved"))
                await LoadPendingRequests();
        }

        private async void OnRejectClicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var item = (PendingItem)btn.CommandParameter;
            if (await _service.UpdateStatusAsync(item.Type, item.Key, "Rejected"))
                await LoadPendingRequests();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }

    public class PendingItem
    {
        public string Key { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string StudentEmail { get; set; }
        public DateTime Date { get; set; }
    }
}