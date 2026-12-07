using System;
using System.Collections.Generic;
using System.Text;

namespace MusicStore
{
    public class CD
    {
        private string albumTitle;
        private string artist;
        private float price;

        public CD(string albumTitle, string artist, float price)
        {
            this.albumTitle = albumTitle;
            this.artist = artist;
            this.price = price;
        }

        public string AlbumTitle
        {
            get { return albumTitle; }
            set { albumTitle = value; }
        }

        public string Artist
        {
            get { return artist; }
            set { artist = value; }
        }

        public float Price
        {
            get { return price; }
            set { price = value; }
        }

        public override string ToString()
        {
            return string.Format("{0} by {1} ({2:C})",
                albumTitle, artist, price);
        }
    }
}
