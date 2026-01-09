using System.Text;
using TrackMate.Models;

namespace TrackMate
{
    public partial class TeacherHistoryPage : ContentPage
    {
        private readonly FirebaseService _service;
        private List<AdminItem> _allItems = new List<AdminItem>();
        private List<AdminItem> _filteredItems = new List<AdminItem>(); // Keep track of what is currently shown

        public TeacherHistoryPage()
        {
            InitializeComponent();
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
                var slips = await _service.GetAdmissionSlipsAsync(null);
                var gatePasses = await _service.GetGatePassesAsync(null);
                var exitPasses = await _service.GetExitPassesAsync(null);

                _allItems.Clear();

                foreach (var s in slips) _allItems.Add(new AdminItem { Key = s.Key, Type = "AdmissionSlip", Title = "Admission Slip", Subtitle = s.Reason, StudentEmail = s.StudentEmail, Status = s.Status, Date = s.RequestDate });
                foreach (var g in gatePasses) _allItems.Add(new AdminItem { Key = g.Key, Type = "GatePass", Title = "Gate Pass", Subtitle = g.ItemsToBring, StudentEmail = g.StudentEmail, Status = g.Status, Date = g.RequestDate });
                foreach (var e in exitPasses) _allItems.Add(new AdminItem { Key = e.Key, Type = "ExitPass", Title = "Exit Pass", Subtitle = e.ReasonCategory, StudentEmail = e.StudentEmail, Status = e.Status, Date = e.RequestDate });

                _allItems = _allItems.OrderByDescending(x => x.Date).ToList();

                // Default filter
                FilterList("Today");
            }
            catch { }
        }

        // --- DOWNLOAD / EXPORT LOGIC ---
        private async void OnDownloadClicked(object sender, EventArgs e)
        {
            if (_filteredItems == null || _filteredItems.Count == 0)
            {
                await DisplayAlert("Empty", "No records to download.", "OK");
                return;
            }

            try
            {
                // 1. Build CSV Content
                var csvBuilder = new StringBuilder();
                csvBuilder.AppendLine("Date,Type,Student Email,Details,Status"); // Headers

                foreach (var item in _filteredItems)
                {
                    // Clean commas from details to avoid breaking CSV format
                    string safeDetails = item.Subtitle?.Replace(",", " ") ?? "";
                    string line = $"{item.Date},{item.Type},{item.StudentEmail},{safeDetails},{item.Status}";
                    csvBuilder.AppendLine(line);
                }

                // 2. Create File Path
                string fileName = $"TrackMate_Report_{DateTime.Now:yyyyMMdd_HHmm}.csv";
                string targetFile = Path.Combine(FileSystem.Current.CacheDirectory, fileName);

                // 3. Write to File
                File.WriteAllText(targetFile, csvBuilder.ToString());

                // 4. Share File (Allows user to save to Drive, Email, or Files)
                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Export Report",
                    File = new ShareFile(targetFile)
                });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Could not export file.", "OK");
            }
        }

        // --- FILTER LOGIC ---
        private void OnFilterDateClicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;

            // Reset Styles
            BtnToday.BackgroundColor = BtnWeek.BackgroundColor = BtnMonth.BackgroundColor = BtnYear.BackgroundColor = BtnAll.BackgroundColor = Color.FromArgb("#E0E0E0");
            BtnToday.TextColor = BtnWeek.TextColor = BtnMonth.TextColor = BtnYear.TextColor = BtnAll.TextColor = Color.FromArgb("#333");

            // Set Active Style
            btn.BackgroundColor = Color.FromArgb("#004B8D");
            btn.TextColor = Colors.White;

            FilterList(btn.Text);
        }

        private void FilterList(string filterType)
        {
            var now = DateTime.Now;
            _filteredItems.Clear();

            switch (filterType)
            {
                case "Today":
                    _filteredItems = _allItems.Where(x => x.Date.Date == now.Date).ToList();
                    break;
                case "This Week":
                    _filteredItems = _allItems.Where(x => x.Date >= now.AddDays(-7)).ToList();
                    break;
                case "This Month":
                    _filteredItems = _allItems.Where(x => x.Date.Month == now.Month && x.Date.Year == now.Year).ToList();
                    break;
                case "This Year":
                    _filteredItems = _allItems.Where(x => x.Date.Year == now.Year).ToList();
                    break;
                default:
                    _filteredItems = new List<AdminItem>(_allItems);
                    break;
            }

            HistoryList.ItemsSource = _filteredItems;
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.NewTextValue))
            {
                FilterList("Today");
            }
            else
            {
                _filteredItems = _allItems.Where(x => x.StudentEmail.ToLower().Contains(e.NewTextValue.ToLower()) || x.Title.ToLower().Contains(e.NewTextValue.ToLower())).ToList();
                HistoryList.ItemsSource = _filteredItems;
            }
        }

        private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();
    }
}