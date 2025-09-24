using System.Collections.Generic;

namespace MusicAlbumExplorer.Models
{
    public class Artist
    {
        public required string Name { get; set; }
        public required string Bio { get; set; }
        public required string Photo { get; set; } 
        public required List<Album> Albums { get; set; }
        public required string Style { get; set; }
    }
}
