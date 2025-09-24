using MusicAlbumExplorer.ViewModels;
using MusicAlbumExplorer.Models;
using MusicAlbumExplorer.Views;


namespace MusicAlbumExplorer;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new ArtistViewModel();
    }

    private async void OnArtistSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Artist selectedArtist)
        {
            await Navigation.PushAsync(new ArtistDetailPage(selectedArtist));
        }
    }

}
