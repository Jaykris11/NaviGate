using Microsoft.Maui.Controls;
using System;
using System.Linq;
using System.Threading.Tasks;
using TrackMate.Models;

namespace TrackMate
{
    public partial class ExitPassPage : ContentPage
    {
        private readonly FirebaseService _service;
        private readonly string _studentEmail;

        private string _selectedCategory = "";
        private string _selectedPriority = "Normal";
        private string _exitMode = "Alone";
        private FileResult _selectedFile;

        public ExitPassPage(string email)
        {
            InitializeComponent();
            _studentEmail = email;
            _service = new FirebaseService();
        }

        protected override async void OnAppearing() { base.OnAppearing(); await LoadData(); }
        private async Task LoadData() { try { HistoryList.ItemsSource = await _service.GetExitPassesAsync(_studentEmail); } catch { } }

        private void OnAddClicked(object sender, EventArgs e) => PopupOverlay.IsVisible = true;
        private void OnCancelClicked(object sender, EventArgs e) { PopupOverlay.IsVisible = false; ResetForm(); }
        private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();

        // 1. CATEGORY LOGIC
        private void OnCategoryClicked(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            _selectedCategory = btn.Text;

            // Visual Updates
            foreach (var child in ReasonButtonsContainer.Children)
            {
                if (child is Button b)
                {
                    b.BackgroundColor = (b.Text == _selectedCategory) ? Color.FromArgb("#BDBDBD") : Color.FromArgb("#E0E0E0");
                    b.TextColor = (b.Text == _selectedCategory) ? Colors.Black : Color.FromArgb("#333");
                }
            }

            // Priority Logic
            if (_selectedCategory == "Family Emergency" || _selectedCategory == "Medical")
            {
                _selectedPriority = "Critical";
                PriorityLabel.TextColor = Colors.Red;
            }
            else if (_selectedCategory == "Personal Matter")
            {
                _selectedPriority = "Moderate";
                PriorityLabel.TextColor = Colors.Orange;
            }
            else
            {
                _selectedPriority = "Normal";
                PriorityLabel.TextColor = Color.FromArgb("#1565C0");
            }
            PriorityLabel.Text = _selectedPriority;
        }

        // 2. MODE LOGIC
        private void OnModeChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value) _exitMode = ((RadioButton)sender).Value.ToString();
        }

        // 3. IMAGE PICKER
        private async void OnUploadClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await FilePicker.Default.PickAsync(new PickOptions { FileTypes = FilePickerFileType.Images });
                if (result != null)
                {
                    _selectedFile = result;
                    LblFileName.Text = result.FileName;
                    ImgPreview.Source = ImageSource.FromFile(result.FullPath);
                    ImgPreview.IsVisible = true;
                }
            }
            catch { await DisplayAlert("Error", "Could not pick file.", "OK"); }
        }

        // 4. SUBMIT LOGIC
        private async void OnSubmitClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedCategory)) { await DisplayAlert("Required", "Select a reason.", "OK"); return; }
            if (_selectedFile == null) { await DisplayAlert("Required", "Proof image is required.", "OK"); return; }

            try
            {
                LoadingSpinner.IsVisible = true;
                LoadingSpinner.IsRunning = true;
                ((Button)sender).IsEnabled = false;

                // Step A: Upload to Cloudinary
                string imageUrl = "";
                using (var stream = await _selectedFile.OpenReadAsync())
                {
                    imageUrl = await _service.UploadImageAsync(stream, _selectedFile.FileName);
                }

                if (string.IsNullOrEmpty(imageUrl))
                {
                    await DisplayAlert("Upload Failed", "Could not upload image. Check internet.", "OK");
                    return;
                }

                // Step B: Create Object

                // *** FIX IS HERE: Convert nullable TimeSpan safely ***
                TimeSpan selectedTime = DepartureTimePicker.Time ?? TimeSpan.Zero;

                DateTime fullDate = DateTime.Today.Add(selectedTime);

                var pass = new ExitPass
                {
                    StudentEmail = _studentEmail,
                    ReasonCategory = _selectedCategory,
                    PriorityLevel = _selectedPriority,
                    SpecificReason = NoteEditor.Text,
                    ExitMode = _exitMode,
                    ImageUrl = imageUrl,
                    DepartureTime = fullDate,
                    RequestDate = DateTime.Now,
                    Status = "Pending"
                };

                // Step C: Save to Firebase
                if (await _service.SubmitRequestAsync(pass, "ExitPass"))
                {
                    await DisplayAlert("Success", "Request Submitted!", "OK");
                    PopupOverlay.IsVisible = false;
                    ResetForm();
                    await LoadData();
                }
                else
                {
                    await DisplayAlert("Error", "Database submission failed.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error Details", ex.Message, "OK");
            }
            finally
            {
                LoadingSpinner.IsRunning = false;
                LoadingSpinner.IsVisible = false;
                ((Button)sender).IsEnabled = true;
            }
        }

        private void ResetForm()
        {
            NoteEditor.Text = "";
            _selectedCategory = "";
            _selectedFile = null;
            ImgPreview.IsVisible = false;
            LblFileName.Text = "No file selected";

            foreach (var child in ReasonButtonsContainer.Children)
            {
                if (child is Button b)
                {
                    b.BackgroundColor = Color.FromArgb("#E0E0E0");
                    b.TextColor = Color.FromArgb("#333");
                }
            }
        }
    }
}