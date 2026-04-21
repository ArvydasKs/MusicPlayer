using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlayerCore
{
    public class PlaylistEnumerator : IEnumerator<Song>
    {
        private readonly List<Song> _songs;
        private readonly List<int> _indexes;
        private int _position = -1;

        public PlaylistEnumerator(List<Song> songs, List<int>? indexes = null)
        {
            _songs = songs;
            _indexes = indexes ?? Enumerable.Range(0, songs.Count).ToList();
        }

        public Song Current => _songs[_indexes[_position]];

        object System.Collections.IEnumerator.Current => Current;

        public bool MoveNext()
        {
            _position++;
            return _position < _songs.Count;
        }

        public void Reset()
        {
            _position = -1;
        }

        public void Dispose() { }
    }
}
