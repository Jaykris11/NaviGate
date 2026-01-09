using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;
using TrackMate.Models;

namespace TrackMate
{
    public partial class AdmissionSlipPage : ContentPage
    {
        private readonly FirebaseService _service;
        private readonly string _studentEmail;
        private FileResult _selectedFile;

        public AdmissionSlipPage(string email)
        {
            InitializeComponent();
            _studentEmail = email;
            _service = new FirebaseService();
        }

        protected override async void OnAppearing() { base.OnAppearing(); await LoadData(); }
        private async Task LoadData() { try { HistoryList.ItemsSource = await _service.GetAdmissionSlipsAsync(_studentEmail); } catch { } }

        private void OnAddClicked(object sender, EventArgs e) => PopupOverlay.IsVisible = true;
        private void OnCancelClicked(object sender, EventArgs e) { PopupOverlay.IsVisible = false; ResetForm(); }
        private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();

        private async void OnAttachClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await FilePicker.Default.PickAsync(new PickOptions { FileTypes = FilePickerFileType.Images });
                if (result != null)
                {
                    _selectedFile = result;
                    FileNameLabel.Text = result.FileName;
                    LetterPreview.Source = ImageSource.FromFile(result.FullPath);
                    LetterPreview.IsVisible = true;
                    UploadBtn.Text = "Change Photo";
                }
            }
            catch { await DisplayAlert("Error", "Could not pick file.", "OK"); }
        }

        private async void OnSubmitClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReasonEditor.Text)) { await DisplayAlert("Required", "Provide a reason.", "OK"); return; }
            if (_selectedFile == null) { await DisplayAlert("Required", "Attach proof.", "OK"); return; }

            try
            {
                LoadingSpinner.IsVisible = true; LoadingSpinner.IsRunning = true; ((Button)sender).IsEnabled = false;

                // 1. Upload
                string imageUrl = "";
                using (var stream = await _selectedFile.OpenReadAsync())
                {
                    imageUrl = await _service.UploadImageAsync(stream, _selectedFile.FileName);
                }

                // 2. Submit
                var slip = new AdmissionSlip
                {
                    StudentEmail = _studentEmail,
                    DateOfEntry = EntryDatePicker.Date,
                    Reason = ReasonEditor.Text,
                    ImageUrl = imageUrl,
                    RequestDate = DateTime.Now,
                    Status = "Pending"
                };

                if (await _service.SubmitRequestAsync(slip, "AdmissionSlip"))
                {
                    await DisplayAlert("Success", "Submitted!", "OK");
                    PopupOverlay.IsVisible = false;
                    ResetForm();
                    await LoadData();
                }
                else await DisplayAlert("Error", "Submission failed.", "OK");
            }
            catch (Exception ex)
            {
                // *** THIS SHOWS THE REAL CLOUDINARY ERROR ***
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
            ReasonEditor.Text = ""; _selectedFile = null;
            LetterPreview.IsVisible = false; FileNameLabel.Text = "No file selected";
            UploadBtn.Text = "Attach Proof";
        }
    }
}