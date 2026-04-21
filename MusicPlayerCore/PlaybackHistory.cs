using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlayerCore
{
    public class PlaybackHistory<T> where T : class, IPlayable
    {
        private Stack<T> history = new Stack<T>();

        public void Add(T item)
        {
            history.Push(item);
        }

        public IEnumerable<T> GetAll()
        {
            foreach (var item in history)
            {
                yield return item;
            }
        }

        public T? GetLastPlayed()
        {
            return history.Count > 0 ? history.Pop() : null;
        }

        public void ClearHistory()
        {
            history.Clear();
        }
    }
}
