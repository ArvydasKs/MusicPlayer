using MusicPlayerApp;
using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

using MusicPlayerCore;

namespace MusicPlayerApp
{
    internal class Program
    {
        private static Playlist? backupPlaylist;
        private static List<String> eventLog = new();
        private static PlaybackHistory<Song> playbackHistory = new();

        private static void OnPlaylistChanged(string message)
        {
            eventLog.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
        }

        [STAThread]
        static void Main(string[] args)
        {
            Playlist playlist = new Playlist();
            playlist.PlaylistChanged += OnPlaylistChanged;

            while (true) // main menu
            {
                ClearConsole();
                TablePrinter.PrintPlaylist(playlist);

                Console.WriteLine("\n[1] Import song(s)");
                Console.WriteLine("[2] Remove song");
                Console.WriteLine("[3] Change song's position");
                Console.WriteLine("[4] Sort playlist");
                Console.WriteLine("[5] Play songs");
                Console.WriteLine("[6] Export playlist");
                Console.WriteLine("[7] Clear playlist");
                Console.WriteLine("[8] Change playlist UI");
                Console.WriteLine("[9] Save backup");
                Console.WriteLine("[10] Load backup");
                Console.WriteLine("[11] Show event log");
                Console.WriteLine("[12] Show playback history");
                Console.WriteLine("[13] Exit program\n");

                Console.Write("\tChoose an operation: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        ImportSongsMenu(playlist);
                        break;
                    case "2":
                        RemoveSong(playlist);
                        break;
                    case "3":
                        ChangeSongPosition(playlist);
                        break;
                    case "4":
                        SortPlaylist(playlist);
                        break;
                    case "5":
                        PlaySongsMenu(playlist);
                        break;
                    case "6":
                        ExportPlaylist(playlist);
                        break;
                    case "7":
                        playlist.Clear();
                        break;
                    case "8":
                        ChangePlaylistUI();
                        break;
                    case "9":
                        SaveBackupPlaylist(playlist);
                        break;
                    case "10":
                        LoadBackupPlaylist(playlist);
                        break;
                    case "11":
                        ShowEventLog();
                        break;
                    case "12":
                        ShowPlayHistory();
                        break;
                    case "13":
                        return;
                    default:
                        continue;
                }
            }
        }

        public static void ClearConsole() // konsoles isvalymas
        {
            Console.SetWindowSize(Console.WindowWidth, Console.WindowHeight);
            Console.SetBufferSize(Console.WindowWidth, Console.WindowHeight);
            Console.Write("\x1b[3J");
            Console.Clear();
        }

        static void ImportSongsMenu(Playlist playlist) // dainu importinimo meniu
        {
            while (true)
            {
                ClearConsole();
                TablePrinter.PrintPlaylist(playlist);

                Console.WriteLine("\n[1] Import songs from folder");
                Console.WriteLine("[2] Import playlist (JSON)");
                Console.WriteLine("[3] Back to main menu\n");

                Console.Write("\tChoose an operation: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        ImportFolder(playlist);
                        break;
                    case "2":
                        ImportPlaylist(playlist);
                        break;
                    case "3":
                        return;
                    default:
                        continue;
                }
            }
        }

        static void SortPlaylist(Playlist playlist) // playlist rusiavimo meniu ir rusiavimas
        {
            while (true)
            {
                ClearConsole();
                TablePrinter.PrintPlaylist(playlist);

                if (playlist.GetSongs().Count == 0)
                {
                    Console.WriteLine("\nPlaylist is empty. Press any key to return.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("\n[1] Sort by artist");
                Console.WriteLine("[2] Sort by album");
                Console.WriteLine("[3] Sort by track number");
                Console.WriteLine("[4] Back to main menu\n");

                Console.Write("\tChoose an operation: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Song.CurrentSortMode = Song.SortMode.Artist;
                        playlist.GetSongs().Sort();
                        break;
                    case "2":
                        Song.CurrentSortMode = Song.SortMode.Album;
                        playlist.GetSongs().Sort();
                        break;
                    case "3":
                        Song.CurrentSortMode = Song.SortMode.Track;
                        playlist.GetSongs().Sort();
                        break;
                    case "4":
                        return;
                    default:
                        continue;
                }

                ClearConsole();
                TablePrinter.PrintPlaylist(playlist);
                Console.WriteLine("\nPlaylist sorted. Press any key to return.");
                Console.ReadKey();
            }
        }

        static void ImportFolder(Playlist playlist) // aplanko ikelimas
        {
            ClearConsole();
            TablePrinter.PrintPlaylist(playlist);

            using (OpenFileDialog dialog = new OpenFileDialog()) // atidaromas windows forms
            {
                dialog.Title = "Select audio files";
                dialog.Multiselect = true;
                dialog.Filter = "Audio Files|*.mp3;*.wav;*.flac";

                DialogResult result = dialog.ShowDialog();

                if (result != DialogResult.OK)
                {
                    Console.WriteLine("\nNo files selected. Press any key to return.");
                    Console.ReadKey();
                    return;
                }

                try
                {
                    foreach (string file in dialog.FileNames)
                    {
                        if (!(file.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
                            file.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) ||
                            file.EndsWith(".flac", StringComparison.OrdinalIgnoreCase)))
                        {
                            throw new UnsupportedFileTypeException(file);
                        }

                        Song song = Song.FromFile(file);
                        playlist += song;
                    }
                }
                catch (UnsupportedFileTypeException ex)
                {
                    Console.WriteLine($"\n{ex.Message} Press any key to return.");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError importing files: {ex.Message} Press any key to return.");
                    Console.ReadKey();
                }
            }
        }

        static void RemoveSong(Playlist playlist) // dainos istrynimas
        {
            ClearConsole();
            TablePrinter.PrintPlaylist(playlist);

            if (playlist.GetSongs().Count == 0)
            {
                Console.WriteLine("\nPlaylist is empty. Press any key to return.");
                Console.ReadKey();
                return;
            }

            Console.Write("\nEnter the index of the song to remove: ");
            if (int.TryParse(Console.ReadLine(), out int index))
            {
                if (index >= 1 && index <= playlist.GetSongs().Count)
                {
                    playlist -= (index - 1);
                }
                else
                {
                    Console.WriteLine("\nInvalid index. Press any key to return.");
                    Console.ReadKey();
                }
            }
            else
            {
                Console.WriteLine("\nInvalid input. Press any key to return.");
                Console.ReadKey();
            }
        }

        static void ExportPlaylist(Playlist playlist) // grojarascio eksportavimas
        {
            ClearConsole();
            TablePrinter.PrintPlaylist(playlist);

            if (playlist.GetSongs().Count == 0)
            {
                Console.WriteLine("\nPlaylist is empty. Press any key to return.");
                Console.ReadKey();
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog()) // atidaromas windows forms
            {
                dialog.Title = "Export playlist as JSON";
                dialog.Filter = "JSON Files|*.json";
                dialog.DefaultExt = "json";
                dialog.AddExtension = true;
                dialog.FileName = "MyPlaylist";

                DialogResult result = dialog.ShowDialog();

                if (result != DialogResult.OK)
                {
                    Console.WriteLine("\nExport cancelled. Press any key to return.");
                    Console.ReadKey();
                    return;
                }

                var playlistData = playlist.GetSongs().Select(s => s.FilePath).ToList();

                try
                {
                    string json = JsonSerializer.Serialize(playlistData, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(dialog.FileName, json);

                    Console.WriteLine("\nPlaylist exported successfully. Press any key to return.");
                    Console.ReadKey();
                }
                catch (Exception e)
                {
                    Console.WriteLine($"\nError exporting playlist: {e.Message}");
                    Console.ReadKey();
                }
            }
        }

        static void ImportPlaylist(Playlist playlist) // grojarascio ikelimas
        {
            ClearConsole();
            TablePrinter.PrintPlaylist(playlist);

            using (OpenFileDialog dialog = new OpenFileDialog()) // windows forms
            {
                dialog.Title = "Select playlist JSON file";
                dialog.Filter = "JSON Files|*.json";

                DialogResult result = dialog.ShowDialog();

                if (result != DialogResult.OK)
                {
                    Console.WriteLine("\nNo file selected. Press any key to return.");
                    Console.ReadKey();
                    return;
                }

                string filePath = dialog.FileName;

                try
                {
                    string jsonContent = File.ReadAllText(filePath);
                    var songPaths = JsonSerializer.Deserialize<List<string>>(jsonContent)
                        ?? throw new PlaylistImportException(filePath, "JSON is empty or null.");

                    if (songPaths.Count == 0)
                        throw new PlaylistImportException(filePath, "Playlist JSON is empty.");

                    var missingFiles = songPaths.Where(p => !File.Exists(p)).ToList(); // jei truksta failu ar neegzistuoja filepath
                    if (missingFiles.Count > 0)
                    {
                        string missingList = string.Join("\n- ", missingFiles);
                        throw new PlaylistImportException(filePath, $"Some files in the playlist could not be found: \n- {missingList}");
                    }

                    playlist.Clear();
                    foreach (string path in songPaths) // prideti dainas is grojarascio
                    {
                        Song song = Song.FromFile(path);
                        playlist += song;
                    }

                    ClearConsole();
                    TablePrinter.PrintPlaylist(playlist);
                    Console.WriteLine("\nPlaylist imported successfully. Press any key to return.");
                    Console.ReadKey();
                }
                catch (PlaylistImportException ex)
                {
                    Console.WriteLine($"\nError importing playlist:\n {ex.Message} \nPress any key to return.");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message} \nPress any key to return.");
                    Console.ReadKey();
                }
            }
        }

        static void ChangeSongPosition(Playlist playlist) // pakeisti dainos pozicija
        {
            ClearConsole();
            TablePrinter.PrintPlaylist(playlist);

            if (playlist.GetSongs().Count == 0)
            {
                Console.WriteLine("\nPlaylist is empty. Press any key to return.");
                Console.ReadKey();
                return;
            }

            Console.Write("\nEnter the index of the song to move (0 to cancel): ");
            if (!int.TryParse(Console.ReadLine(), out int oldIndex) || oldIndex < 0 || oldIndex > playlist.GetSongs().Count)
            {
                Console.WriteLine("\nInvalid index. Press any key to return.");
                Console.ReadKey();
                return;
            }

            if (oldIndex == 0) return;

            ClearConsole();
            TablePrinter.PrintPlaylist(playlist);

            Console.Write("\nEnter the new position for the song (0 to cancel): ");
            if (!int.TryParse(Console.ReadLine(), out int newIndex) || newIndex < 0 || newIndex > playlist.GetSongs().Count)
            {
                Console.WriteLine("\nInvalid index. Press any key to return.");
                Console.ReadKey();
                return;
            }

            if (newIndex == 0) return;

            playlist.MoveSong(oldIndex - 1, newIndex - 1); // dainu swappinimas
            ClearConsole();
            TablePrinter.PrintPlaylist(playlist);
        }

        static void PlaySongsMenu(Playlist playlist) // dainu paleidimo meniu
        {
            while (true)
            {
                ClearConsole();
                TablePrinter.PrintPlaylist(playlist);

                int songCount = playlist.GetSongs().Count;
                if (songCount == 0)
                {
                    Console.WriteLine("\nPlaylist is empty. Press any key to return.");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("\n[1] Play playlist in order");
                Console.WriteLine("[2] Shuffle playlist");
                Console.WriteLine("[3] Play from a specific song");
                Console.WriteLine("[4] Back to main menu\n");

                Console.Write("\tChoose an operation: ");
                string choice = Console.ReadLine() ?? "";

                List<int> playQueueIndexes;

                switch (choice)
                {
                    case "1" when songCount > 0: // is eiles
                        playQueueIndexes = Enumerable.Range(0, songCount).ToList();
                        break;

                    case "2" when songCount > 1: // shuffle
                        playQueueIndexes = Enumerable.Range(0, songCount).ToList();
                        playQueueIndexes = playQueueIndexes.Shuffle();
                        break;

                    case "3" when songCount > 0: // nuo tam tikros dainos is eiles
                        Console.Write("\nEnter the song number to start from: ");
                        if (int.TryParse(Console.ReadLine(), out int startIndex) &&
                            startIndex >= 1 && startIndex <= songCount)
                        {
                            playQueueIndexes = Enumerable.Range(0, songCount).Skip(startIndex - 1)
                                .Concat(Enumerable.Range(0, startIndex - 1)).ToList();
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid index. Press any key to return.");
                            Console.ReadKey();
                            continue;
                        }
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("\nInvalid choice. Press any key to return.");
                        Console.ReadKey();
                        continue;
                }

                PlaySongs(playlist, playQueueIndexes);
                return;
            }
        }

        static void PlaySongs(Playlist playlist, List<int> playQueueIndexes) // dainu paleidimas
        {
            using var enumerator = new PlaylistEnumerator(playlist.GetSongs(), playQueueIndexes);
            Song? currentSong = null;

            while (true)
            {
                if (currentSong is not null)
                {
                    currentSong.Stop();
                }

                if (!enumerator.MoveNext())
                {
                    enumerator.Reset();
                    enumerator.MoveNext();
                }

                currentSong = enumerator.Current;
                ClearConsole();
                TablePrinter.PrintPlaylist(playlist);

                currentSong.Play();
                playbackHistory.Add(currentSong);

                var (title, artist) = currentSong;
                Console.WriteLine($"\nNow playing: {artist} - {title}");
                //Console.WriteLine("Now playing: " + currentSong.ToString("F", null));
                Console.WriteLine("\n[1] Next song");
                Console.WriteLine("[2] Back to main menu");

                string choice;
                do
                {
                    choice = Console.ReadLine() ?? "";
                }
                while (choice != "1" && choice != "2");
                
                if (choice == "2")
                {
                    currentSong.Stop();
                    return;
                }
            }
        }

        static void ChangePlaylistUI() // ui keitimas
        {
            while (true)
            {
                ClearConsole();
                Console.WriteLine($"Current visible playlist columns: {TablePrinter.visibleColumns}\n");

                Console.WriteLine("[1] Title");
                Console.WriteLine("[2] Artist");
                Console.WriteLine("[3] Album");
                Console.WriteLine("[4] Year");
                Console.WriteLine("[5] Track Number");
                Console.WriteLine("[6] Duration");
                Console.WriteLine("[7] File Name");
                Console.WriteLine("[8] Back to main menu\n");

                Console.Write("\tEnter a number to toggle column: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        TablePrinter.visibleColumns ^= TableColumns.Title;
                        break;
                    case "2":
                        TablePrinter.visibleColumns ^= TableColumns.Artist;
                        break;
                    case "3":
                        TablePrinter.visibleColumns ^= TableColumns.Album;
                        break;
                    case "4":
                        TablePrinter.visibleColumns ^= TableColumns.Year;
                        break;
                    case "5":
                        TablePrinter.visibleColumns ^= TableColumns.Number;
                        break;
                    case "6":
                        TablePrinter.visibleColumns ^= TableColumns.Duration;
                        break;
                    case "7":
                        TablePrinter.visibleColumns ^= TableColumns.FileName;
                        break;
                    case "8":
                        return;
                    default:
                        continue;
                }
            }
        }

        static void SaveBackupPlaylist(Playlist playlist)
        {
            ClearConsole();
            TablePrinter.PrintPlaylist(playlist);

            backupPlaylist = (Playlist)playlist.Clone();
            Console.WriteLine("\nCurrent playlist saved as a backup. Press any key to return.");
            Console.ReadKey();
            return;
        }

        static void LoadBackupPlaylist(Playlist playlist)
        {
            if (backupPlaylist != null)
            {
                playlist.Clear();
                foreach (var song in backupPlaylist.GetSongs())
                {
                    playlist += song;
                }

                ClearConsole();
                TablePrinter.PrintPlaylist(playlist);
                Console.WriteLine("\nLoaded playlist from backup. Press any key to return.");
                Console.ReadKey();
                return;
            }
            else
            {
                ClearConsole();
                TablePrinter.PrintPlaylist(playlist);
                Console.WriteLine("\nCan't load from backup because the backup wasn't set up. Press any key to return.");
                Console.ReadKey();
                return;
            }
        }

        static void ShowEventLog()
        {
            ClearConsole();

            if (eventLog.Count == 0)
            {
                Console.WriteLine("No events yet. Press any key to return.");
                Console.ReadKey();
                return;
            }

            foreach (var log in eventLog)
            {
                Console.WriteLine(log);
            }

            Console.ReadKey();
        }

        static void ShowPlayHistory()
        {
            ClearConsole();
            var history = playbackHistory.GetAll().ToList();

            if (history.Count == 0)
            {
                Console.WriteLine("No playback history yet. Press any key to return.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("PLAY HISTORY (latest first):\n");

            foreach (var song in history)
            {
                var (title, artist) = song;
                Console.WriteLine($"{artist} - {title}");
            }

            Console.ReadKey();
        }
    }
}