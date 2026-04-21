using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlayerCore
{
    public static class PlaylistExtensions
    {
        public static TimeSpan TotalDuration(this Playlist playlist) // extension metodas, grazina bendra trukme
        {
            return playlist.GetSongs().Aggregate(TimeSpan.Zero, (sum, s) => sum + s.Duration);
        }

        public static string ToStandardTimeFormat(this TimeSpan timeSpan) // extension metodas, grazina laika formatu HH:MM:SS
        {
            return timeSpan.ToString(@"hh\:mm\:ss");
        }
    }

    public static class SongExtensions
    {
        public static void Deconstruct(this Song song, out string title, out string artist) // extension dekonstruktorius
        {
            title = song.Title;
            artist = song.Artist;
        }
    }

    public static class ListExtensions
    {
        public static List<T> Shuffle<T>(this List<T> list) // generic extension metodas, sumaiso sarasa
        {
            Random rng = new Random();

            for (int i = list.Count - 1; i > 0; i--)
            {
                int k = rng.Next(i + 1);
                T temp = list[k];
                list[k] = list[i];
                list[i] = temp;
            }
            return list;
        }
    }
}
