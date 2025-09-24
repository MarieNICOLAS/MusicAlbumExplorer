using System.Collections.Generic;

namespace MusicAlbumExplorer.Models
{
    public class Album
    {
        public string Title { get; set; }
        public int Year { get; set; }
        public string Cover { get; set; } // URL ou image
        public List<Song> Songs { get; set; }
    }
}
