using TrackMate.Models;

namespace TrackMate
{
    public partial class RequestTrackerPage : ContentPage
    {
        private readonly FirebaseService _service;
        private readonly string _studentEmail;

        public RequestTrackerPage(string email)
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
                var slips = await _service.GetAdmissionSlipsAsync(_studentEmail);
                var gatePasses = await _service.GetGatePassesAsync(_studentEmail);
                var exitPasses = await _service.GetExitPassesAsync(_studentEmail);

                var list = new List<TrackerItem>();

                // Consolidate data
                foreach (var s in slips) list.Add(CreateTrackerItem("Admission Slip", s.RequestDate, s.Status));
                foreach (var g in gatePasses) list.Add(CreateTrackerItem("Gate Pass", g.RequestDate, g.Status));
                foreach (var e in exitPasses) list.Add(CreateTrackerItem("Exit Pass", e.RequestDate, e.Status));

                TrackerList.ItemsSource = list.OrderByDescending(x => x.Date).ToList();
            }
            catch { }
        }

        private TrackerItem CreateTrackerItem(string title, DateTime date, string status)
        {
            var item = new TrackerItem
            {
                Title = title,
                Date = date,
                Status = status,
                Step1Color = Color.FromArgb("#E0E0E0"), // Default Gray
                Step2Color = Color.FromArgb("#E0E0E0")  // Default Gray
            };

            // *** VISUAL STATUS LOGIC ***

            // 1. TEACHER APPROVED (Step 2 Green)
            if (status == "Teacher Approved")
            {
                item.Step1Color = Color.FromArgb("#2E7D32"); // Green
                item.Step2Color = Color.FromArgb("#E0E0E0"); // Gray (Waiting for DO)
            }
            // 2. DO APPROVED (Step 2 & 3 Green)
            else if (status == "DO Approved" || status == "Approved")
            {
                item.Step1Color = Color.FromArgb("#2E7D32"); // Green
                item.Step2Color = Color.FromArgb("#2E7D32"); // Green
            }
            // 3. REJECTED (Red)
            else if (status == "Rejected")
            {
                item.Step1Color = Colors.Red;
                item.Step2Color = Colors.Red;
            }

            return item;
        }

        private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();
    }

    public class TrackerItem
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public Color Step1Color { get; set; }
        public Color Step2Color { get; set; }
    }
}