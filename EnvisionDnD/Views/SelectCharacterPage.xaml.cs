using System.Collections.ObjectModel;
using EnvisionDnD.Services;

namespace EnvisionDnD.Views
{
    public partial class SelectCharacterPage : ContentPage
    {
        private readonly CharacterService _characters;

        public ObservableCollection<CharacterListItem> Items { get; } = new();

        // guard against re-entrancy
        private bool _isLoading;

        public SelectCharacterPage(CharacterService characters)
        {
            InitializeComponent();
            _characters = characters;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadAsync();
        }

        private async Task LoadAsync()
        {
            if (_isLoading) return;
            _isLoading = true;

            try
            {
                Items.Clear();
                var rows = await _characters.GetCharactersAsync();
                foreach (var row in rows)
                    Items.Add(row);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error loading characters", ex.Message, "OK");
            }
            finally
            {
                if (RefreshView.IsRefreshing)
                    RefreshView.IsRefreshing = false;

                _isLoading = false;
            }
        }

        private async void OnRefresh(object sender, EventArgs e) => await LoadAsync();

        // Whole-card tap handler
        private async void OnCharacterTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is CharacterListItem item)
            {
                // Navigate to your campaign picker for this character.
                await Shell.Current.GoToAsync("///campaigns?characterId=" + item.Id);
            }
        }

        private async void OnCreateCharacterClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Create", "New Character flow coming soon.", "OK");
            // await Shell.Current.GoToAsync("create-character");
        }
    }
}
