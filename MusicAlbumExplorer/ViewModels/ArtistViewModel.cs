using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MusicAlbumExplorer.Models;

namespace MusicAlbumExplorer.ViewModels
{
    public class ArtistViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Artist> Artists { get; set; }

        public ObservableCollection<Artist> FilteredArtists { get; set; }

        public List<string> Styles { get; set; }
        public List<int> Years { get; set; }

        private string searchText;
        public string SearchText
        {
            get => searchText;
            set
            {
                if (searchText != value)
                {
                    searchText = value;
                    OnPropertyChanged();
                    ApplyFilters();
                }
            }
        }

        private string selectedStyle;
        public string SelectedStyle
        {
            get => selectedStyle;
            set
            {
                if (selectedStyle != value)
                {
                    selectedStyle = value;
                    OnPropertyChanged();
                    ApplyFilters();
                }
            }
        }

        private int selectedYear;
        public int SelectedYear
        {
            get => selectedYear;
            set
            {
                if (selectedYear != value)
                {
                    selectedYear = value;
                    OnPropertyChanged();
                    ApplyFilters();
                }
            }
        }

        public ArtistViewModel()
        {
            Artists = new ObservableCollection<Artist>
            {
                new Artist
                {
                    Name = "Stromae",
                    Bio = "Artiste belge mêlant électro et chanson française.",
                    Photo = "https://upload.wikimedia.org/wikipedia/commons/6/6a/Stromae.jpg",
                    Style = "Pop",
                    Albums = new List<Album>
                    {
                        new Album
                        {
                            Title = "Racine Carrée",
                            Year = 2013,
                            Cover = "",
                            Songs = new List<Song>
                            {
                                new Song { Title = "Formidable", YouTubeUrl = "https://youtu.be/S_xH7noaqTA" },
                                new Song { Title = "Papaoutai", YouTubeUrl = "https://youtu.be/oiKj0Z_Xnjc" }
                            }
                        }
                    }
                },
                new Artist
                {
                    Name = "Ed Sheeran",
                    Bio = "Chanteur et auteur-compositeur britannique.",
                    Photo = "https://upload.wikimedia.org/wikipedia/commons/4/45/Ed_Sheeran-6886_%28cropped%29.jpg",
                    Style = "Folk",
                    Albums = new List<Album>
                    {
                        new Album
                        {
                            Title = "Divide",
                            Year = 2017,
                            Cover = "",
                            Songs = new List<Song>
                            {
                                new Song { Title = "Shape of You", YouTubeUrl = "https://youtu.be/JGwWNGJdvx8" },
                                new Song { Title = "Perfect", YouTubeUrl = "https://youtu.be/2Vv-BfVoq4g" }
                            }
                        }
                    }
                }
            };

            Styles = new List<string> { "Pop", "Folk", "Rap", "Rock", "Classique" };
            Years = Artists.SelectMany(a => a.Albums.Select(al => al.Year)).Distinct().OrderByDescending(y => y).ToList();

            FilteredArtists = new ObservableCollection<Artist>(Artists);
        }

        private void ApplyFilters()
        {
            var filtered = Artists.Where(a =>
                (string.IsNullOrWhiteSpace(SearchText) || a.Name.ToLower().Contains(SearchText.ToLower())) &&
                (string.IsNullOrWhiteSpace(SelectedStyle) || a.Style == SelectedStyle) &&
                (SelectedYear == 0 || a.Albums.Any(al => al.Year == SelectedYear))
            ).ToList();

            FilteredArtists.Clear();
            foreach (var artist in filtered)
                FilteredArtists.Add(artist);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

