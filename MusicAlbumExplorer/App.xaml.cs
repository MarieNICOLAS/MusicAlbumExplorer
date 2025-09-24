namespace MusicAlbumExplorer;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Afficher la page d'accueil avec une barre de navigation
        MainPage = new NavigationPage(new MainPage());
    }
}
