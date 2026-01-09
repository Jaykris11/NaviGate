using TrackMate.Models;

namespace TrackMate
{
    public partial class GatePassPage : ContentPage
    {
        private readonly FirebaseService _service;
        private readonly string _studentEmail;

        public GatePassPage(string email)
        {
            InitializeComponent();
            _studentEmail = email;
            _service = new FirebaseService();
        }

        // 1. Load Data on Start
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadData();
        }

        // 2. The Loading Function
        private async Task LoadData()
        {
            try
            {
                // Now calling the specific Gate Pass reader
                var requests = await _service.GetGatePassesAsync(_studentEmail);
                HistoryList.ItemsSource = requests;
            }
            catch
            {
                // Handle silently
            }
        }

        // --- POPUP CONTROLS ---
        private void OnAddClicked(object sender, EventArgs e) => PopupOverlay.IsVisible = true;
        private void OnCancelClicked(object sender, EventArgs e) => PopupOverlay.IsVisible = false;
        private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();

        // --- QUICK SUGGESTION ---
        private void OnSuggestionClicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            string item = btn.Text.Replace("+ ", "");

            if (string.IsNullOrEmpty(ItemsEntry.Text))
                ItemsEntry.Text = item;
            else
                ItemsEntry.Text += $", {item}";
        }

        // --- SUBMIT LOGIC ---
        private async void OnSubmitClicked(object sender, EventArgs e)
        {
            // A. Validate
            if (string.IsNullOrWhiteSpace(ItemsEntry.Text) || string.IsNullOrWhiteSpace(ReasonEditor.Text))
            {
                await DisplayAlert("Required", "Please list items and a reason.", "OK");
                return;
            }

            // B. Create Object
            var pass = new GatePass
            {
                StudentEmail = _studentEmail,
                DateNeeded = (DateTime)DateNeededPicker.Date, // Strict DateTime
                ItemsToBring = ItemsEntry.Text,
                Purpose = ReasonEditor.Text,
                RequestDate = DateTime.Now,
                Status = "Pending"
            };

            // C. Submit
            try
            {
                LoadingSpinner.IsVisible = true;
                LoadingSpinner.IsRunning = true;
                ((Button)sender).IsEnabled = false;

                bool success = await _service.SubmitRequestAsync(pass, "GatePass");

                if (success)
                {
                    await DisplayAlert("Success", "Gate Pass Requested!", "OK");

                    // Clear Form
                    ItemsEntry.Text = "";
                    ReasonEditor.Text = "";

                    // Close Popup & Refresh List
                    PopupOverlay.IsVisible = false;
                    await LoadData(); // <--- This updates the list immediately
                }
                else
                {
                    await DisplayAlert("Error", "Submission failed.", "OK");
                }
            }
            catch
            {
                await DisplayAlert("Error", "An error occurred.", "OK");
            }
            finally
            {
                LoadingSpinner.IsRunning = false;
                LoadingSpinner.IsVisible = false;
                ((Button)sender).IsEnabled = true;
            }
        }
    }
}