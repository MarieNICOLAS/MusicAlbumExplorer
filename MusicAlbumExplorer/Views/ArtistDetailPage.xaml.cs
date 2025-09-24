using MusicAlbumExplorer.Models;

namespace MusicAlbumExplorer.Views
{
    public partial class ArtistDetailPage : ContentPage
    {
        public ArtistDetailPage(Artist artist)
        {
            InitializeComponent();
            BindingContext = artist;
        }

        private async void OnAlbumSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Album selectedAlbum)
            {
                await Navigation.PushAsync(new AlbumDetailPage(selectedAlbum));
            }
        }
    }
}
