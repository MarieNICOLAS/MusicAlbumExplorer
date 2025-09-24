using MusicAlbumExplorer.Models;

namespace MusicAlbumExplorer.Views
{
    public partial class AlbumDetailPage : ContentPage
    {
        public AlbumDetailPage(Album album)
        {
            InitializeComponent();
            BindingContext = album;
        }

        private async void OnSongClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var url = button?.CommandParameter as string;

            if (!string.IsNullOrWhiteSpace(url))
                await Launcher.Default.OpenAsync(url);
        }
    }
}
