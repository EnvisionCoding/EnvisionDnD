using System.Collections.ObjectModel;
using EnvisionDnD.Services;

namespace EnvisionDnD.Views
{
    // Receives characterId (your template id) via Shell navigation
    [QueryProperty(nameof(CharacterTemplateId), "characterId")]
    public partial class SelectCampaignPage : ContentPage
    {
        private readonly CampaignService _campaigns;

        public ObservableCollection<CampaignListItem> Items { get; } = new();

        private long _characterTemplateId;
        public long CharacterTemplateId
        {
            get => _characterTemplateId;
            set
            {
                _characterTemplateId = value;
                _ = LoadAsync();
            }
        }

        private bool _loading;

        public SelectCampaignPage(CampaignService campaigns)
        {
            InitializeComponent();
            _campaigns = campaigns;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (Items.Count == 0) await LoadAsync();
        }

        private async Task LoadAsync()
        {
            if (_loading || _characterTemplateId <= 0) return;
            _loading = true;

            try
            {
                Items.Clear();
                var rows = await _campaigns.GetCampaignsForTemplateAsync(_characterTemplateId);
                foreach (var r in rows) Items.Add(r);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                if (RefreshView.IsRefreshing)
                    RefreshView.IsRefreshing = false;
                _loading = false;
            }
        }

        private async void OnRefresh(object sender, EventArgs e) => await LoadAsync();

        private async void OnCampaignTapped(object sender, TappedEventArgs e)
        {
            if (e?.Parameter is CampaignListItem item)
            {
                // TODO: Navigate to your next screen (e.g., session/play page)
                // If you have a route named "play" that accepts ccId:
                // var nav = new Dictionary<string, object> { ["ccId"] = item.CampaignCharacterId };
                // await Shell.Current.GoToAsync("play", nav);

                // For now, show a confirmation so you can verify tap works:
                await DisplayAlert("Campaign selected",
                    $"{item.Name} — Lv {item.Level}\nLast played: {item.LastPlayedLabel}",
                    "OK");
            }
        }

        private async void OnCreateCampaignClicked(object sender, EventArgs e)
        {
            // Example: pass the template id so the create screen can link it
            await Shell.Current.GoToAsync($"create-campaign?characterId={_characterTemplateId}");
        }
    }
}
