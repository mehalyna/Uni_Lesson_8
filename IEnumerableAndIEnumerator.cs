using System.Collections;

namespace Uni_Lesson_8
{
    /// <summary>
    /// Demonstrates IEnumerable and IEnumerator interfaces
    /// IEnumerable: Exposes an enumerator for iteration
    /// IEnumerator: Supports simple iteration over a collection
    /// </summary>
    public class IEnumerableAndIEnumeratorDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== IEnumerable and IEnumerator Demo ===\n");

            var playlist = new MusicPlaylist();
            playlist.AddSong(new Song("Bohemian Rhapsody", "Queen"));
            playlist.AddSong(new Song("Stairway to Heaven", "Led Zeppelin"));
            playlist.AddSong(new Song("Hotel California", "Eagles"));
            playlist.AddSong(new Song("Imagine", "John Lennon"));

            Console.WriteLine("1. Using IEnumerator directly:");
            IEnumerator enumerator = playlist.GetEnumerator();
            while (enumerator.MoveNext())
            {
                var song = (Song)enumerator.Current;
                Console.WriteLine($"  ? {song}");
            }
            enumerator.Reset(); // Reset to beginning

            Console.WriteLine("\n2. Using foreach (which uses IEnumerable internally):");
            foreach (Song song in playlist)
            {
                Console.WriteLine($"  ? {song}");
            }

            Console.WriteLine("\n3. Generic IEnumerable<T> and IEnumerator<T>:");
            var genericPlaylist = new GenericMusicPlaylist();
            genericPlaylist.AddSong(new Song("Purple Rain", "Prince"));
            genericPlaylist.AddSong(new Song("Billie Jean", "Michael Jackson"));

            foreach (var song in genericPlaylist)
            {
                Console.WriteLine($"  ? {song}");
            }

            Console.WriteLine();
        }
    }

    public class Song
    {
        public string Title { get; set; }
        public string Artist { get; set; }

        public Song(string title, string artist)
        {
            Title = title;
            Artist = artist;
        }

        public override string ToString() => $"{Title} - {Artist}";
    }

    // Non-generic IEnumerable implementation
    public class MusicPlaylist : IEnumerable
    {
        private readonly List<Song> _songs = new List<Song>();

        public void AddSong(Song song) => _songs.Add(song);

        public IEnumerator GetEnumerator()
        {
            return new MusicEnumerator(_songs);
        }
    }

    // Non-generic IEnumerator implementation
    public class MusicEnumerator : IEnumerator
    {
        private readonly List<Song> _songs;
        private int _position = -1;

        public MusicEnumerator(List<Song> songs)
        {
            _songs = songs;
        }

        public object Current
        {
            get
            {
                if (_position < 0 || _position >= _songs.Count)
                    throw new InvalidOperationException();
                return _songs[_position];
            }
        }

        public bool MoveNext()
        {
            _position++;
            return _position < _songs.Count;
        }

        public void Reset()
        {
            _position = -1;
        }
    }

    // Generic IEnumerable<T> implementation
    public class GenericMusicPlaylist : IEnumerable<Song>
    {
        private readonly List<Song> _songs = new List<Song>();

        public void AddSong(Song song) => _songs.Add(song);

        public IEnumerator<Song> GetEnumerator()
        {
            return new GenericMusicEnumerator(_songs);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // Generic IEnumerator<T> implementation
    public class GenericMusicEnumerator : IEnumerator<Song>
    {
        private readonly List<Song> _songs;
        private int _position = -1;

        public GenericMusicEnumerator(List<Song> songs)
        {
            _songs = songs;
        }

        public Song Current
        {
            get
            {
                if (_position < 0 || _position >= _songs.Count)
                    throw new InvalidOperationException();
                return _songs[_position];
            }
        }

        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            _position++;
            return _position < _songs.Count;
        }

        public void Reset()
        {
            _position = -1;
        }

        public void Dispose()
        {
            // Cleanup if needed
        }
    }
}
