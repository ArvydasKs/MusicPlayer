using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlayerCore
{
    public sealed class Playlist : IEnumerable<Song>, ICloneable
    {
        private List<Song> songs;
        public event Action<string>? PlaylistChanged;

        public Playlist()
        {
            songs = new List<Song>();
        }

        public void AddSong(Song song) // prideti daina
        {
            if (songs.Contains(song))
                return;

            songs.Add(song);
            OnPlaylistChanged($"Added '{song.Title}' by {song.Artist}");
        }

        public static Playlist operator +(Playlist playlist, Song song) // operatorius +
        {
            playlist.AddSong(song);
            return playlist;
        }

        public void RemoveSong(int index) // istrinti daina
        {
            if (index < 0 || index >= songs.Count)
            {
                Console.WriteLine("Invalid song index.");
                return;
            }

            var removed = songs[index];
            songs.RemoveAt(index);
            OnPlaylistChanged($"Removed '{removed.Title}' by {removed.Artist}");
        }

        public static Playlist operator -(Playlist playlist, int index) // operatorius -
        {
            playlist.RemoveSong(index);
            return playlist;
        }

        public void MoveSong(int oldIndex, int newIndex) // perkelti daina
        {
            if (oldIndex < 0 || oldIndex >= songs.Count || newIndex < 0 || newIndex >= songs.Count)
            {
                Console.WriteLine("Invalid song index.");
                return;
            }

            var song = songs[oldIndex];
            songs.RemoveAt(oldIndex);
            songs.Insert(newIndex, song);
            OnPlaylistChanged($"Moved '{song.Title}' to position {newIndex + 1}");
        }

        public List<Song> GetSongs() // visos dainos
        {
            return songs;
        }

        public void Clear() // istrinti grojarasti
        {
            songs = new List<Song>();
            OnPlaylistChanged("Playlist cleared");
        }

        public IEnumerator<Song> GetEnumerator() // IEnumerator
        {
            return new PlaylistEnumerator(songs);
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public object Clone() // ICloneable: naudojamas backup'ui
        {
            Playlist copy = new Playlist();

            foreach (var song in songs)
            {
                var clonedSong = Song.FromFile(song.FilePath);
                copy.AddSong(clonedSong);
            }

            return copy;
        }

        private void OnPlaylistChanged(string message)
        {
            PlaylistChanged?.Invoke(message);
        }
    }
}
