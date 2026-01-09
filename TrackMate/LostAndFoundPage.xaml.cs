using TrackMate.Models;

namespace TrackMate
{
    public partial class LostAndFoundPage : ContentPage
    {
        private readonly FirebaseService _service;
        private List<LostAndFoundItem> _allItems = new List<LostAndFoundItem>();

        public LostAndFoundPage()
        {
            InitializeComponent();
            _service = new FirebaseService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadItems();
        }

        private async Task LoadItems()
        {
            try
            {
                var items = await _service.GetLostAndFoundItemsAsync();
                _allItems = items;
                ItemsList.ItemsSource = _allItems;
            }
            catch
            {
                // Handle error
            }
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.NewTextValue))
            {
                ItemsList.ItemsSource = _allItems;
            }
            else
            {
                // Filter by Name or Location
                ItemsList.ItemsSource = _allItems.Where(i =>
                    (i.ItemName?.ToLower().Contains(e.NewTextValue.ToLower()) ?? false) ||
                    (i.LocationFound?.ToLower().Contains(e.NewTextValue.ToLower()) ?? false)
                ).ToList();
            }
        }

        private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();

        private async void OnClaimClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Claim Item", "Please proceed to the Discipline Office (DO) to claim this item. Bring your ID.", "OK");
        }
    }
}