using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TagLib;
using NAudio.Wave;

namespace MusicPlayerCore
{
    public sealed class Song : IPlayable, IComparable<Song>, IEquatable<Song>, IFormattable
    {
        private IWavePlayer? waveOut;
        private AudioFileReader? audioFile;

        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public int Year { get; set; }
        public int Number { get; set; }
        public TimeSpan Duration { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public static SortMode CurrentSortMode { get; set; }

        public Song(string title, string artist, string album, int year, int number, TimeSpan duration, string fileName, string filePath)
        {
            Title = title;
            Artist = artist;
            Album = album;
            Year = year;
            Number = number;
            Duration = duration;
            FileName = fileName;
            FilePath = filePath;
        }

        static Song() // statinis konstruktorius
        {
            CurrentSortMode = SortMode.Artist;
        }

        public enum SortMode // reikalinga IComparable
        {
            Artist,
            Album,
            Track
        }

        public void Play() // paleisti daina
        {
            Stop();

            try
            {
                audioFile = new AudioFileReader(FilePath);
                waveOut = new WaveOutEvent();
                waveOut.Init(audioFile);
                waveOut.Play();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error playing '{Title}': {e.Message}");
            }
        }

        public void Stop() // sustabdyti daina
        {
            if (waveOut != null)
            {
                waveOut.Stop();
                waveOut.Dispose();
                waveOut = null;
            }

            if (audioFile != null)
            {
                audioFile.Dispose();
                audioFile = null;
            }
        }

        public static Song FromFile(string path) // isgauti metadata info is failo
        {
            string fileName = Path.GetFileName(path);

            try
            {
                var file = TagLib.File.Create(path);

                string title = string.IsNullOrWhiteSpace(file.Tag.Title) ? "Unknown Title" : file.Tag.Title;
                string artist = string.IsNullOrWhiteSpace(file.Tag.FirstPerformer) ? "Unknown Artist" : file.Tag.FirstPerformer;
                string album = string.IsNullOrWhiteSpace(file.Tag.Album) ? "Unknown Album" : file.Tag.Album;
                int year = (int)file.Tag.Year;
                int number = (int)file.Tag.Track;
                TimeSpan duration = file.Properties.Duration;

                return new Song(title, artist, album, year, number, duration, fileName, path);
            }
            catch
            {
                return new Song(
                    Path.GetFileNameWithoutExtension(path),
                    "Unknown Artist",
                    "Unknown Album",
                    0,
                    0,
                    TimeSpan.Zero,
                    fileName,
                    path
                    );
            }
        }

        public int CompareTo(Song? other) // rusiavimas pagal sortmode, IComparable
        {
            if (other == null) return 1;

            switch (CurrentSortMode)
            {
                case SortMode.Artist:
                    string artist1 = this.Artist == "Unknown Artist" ? char.MaxValue.ToString() : this.Artist;
                    string artist2 = other.Artist == "Unknown Artist" ? char.MaxValue.ToString() : other.Artist;
                    return string.Compare(artist1, artist2, StringComparison.OrdinalIgnoreCase);

                case SortMode.Album:
                    string album1 = this.Album == "Unknown Album" ? char.MaxValue.ToString() : this.Album;
                    string album2 = other.Album == "Unknown Album" ? char.MaxValue.ToString() : other.Album;
                    int albumCompare = string.Compare(album1, album2, StringComparison.OrdinalIgnoreCase);
                    if (albumCompare != 0) return albumCompare;

                    //Rusiuoti dar po numerius
                    int track1 = this.Number == 0 ? int.MaxValue : this.Number;
                    int track2 = other.Number == 0 ? int.MaxValue : other.Number;
                    return track1.CompareTo(track2);

                case SortMode.Track:
                    int t1 = this.Number == 0 ? int.MaxValue : this.Number;
                    int t2 = other.Number == 0 ? int.MaxValue : other.Number;
                    return t1.CompareTo(t2);

                default:
                    return 0;
            }
        }

        public bool Equals(Song? other) // del album sortinimo, nepasikartojanciu dainu, IEquatable
        {
            if (other == null) return false;
            return string.Equals(FilePath, other.FilePath, StringComparison.OrdinalIgnoreCase);
        }

        public override bool Equals(object? obj)
        {
            return obj is Song other && Equals(other);
        }

        public override int GetHashCode()
        {
            return FilePath.ToLower().GetHashCode();
        }

        public string ToString(string? format, IFormatProvider? formatProvider) // iformattable, paversti i string
        {
            if (string.IsNullOrEmpty(format)) format = "G";

            return format.ToUpperInvariant() switch
            {
                "G" => $"{Artist} - {Title}",
                "T" => Title,
                "A" => Artist,
                "AL" => Album,
                "Y" => Year.ToString(),
                "N" => Number.ToString(),
                "D" => Duration.ToString(@"mm\:ss"),
                "F" => FileName,
                "P" => FilePath,
                _ => $"{Artist} - {Title}"
            };
        }

        public override string ToString()
        {
            return ToString("G", null);
        }
    }
}
