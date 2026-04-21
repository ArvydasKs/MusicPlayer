using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ConsoleTables;

namespace MusicPlayerCore
{
    [Flags]
    public enum TableColumns // stulpeliu flags, ka rodyti ekrane
    {
        None = 0,
        Title = 1 << 0,
        Artist = 1 << 1,
        Album = 1 << 2,
        Year = 1 << 3,
        Number = 1 << 4,
        Duration = 1 << 5,
        FileName = 1 << 6
    }

    public static class TablePrinter
    {
        public static TableColumns visibleColumns = TableColumns.Title
                                                    | TableColumns.Artist
                                                    | TableColumns.Album
                                                    | TableColumns.Year
                                                    | TableColumns.Number
                                                    | TableColumns.Duration
                                                    | TableColumns.FileName;

        public static void PrintPlaylist(Playlist playlist)
        {
            var headers = new List<string>(); // stulpeliai ir ju pavadinimai
            headers.Add("No.");
            if ((visibleColumns & TableColumns.Title) != 0) headers.Add("Title");
            if ((visibleColumns & TableColumns.Artist) != 0) headers.Add("Artist");
            if ((visibleColumns & TableColumns.Album) != 0) headers.Add("Album");
            if ((visibleColumns & TableColumns.Year) != 0) headers.Add("Year");
            if ((visibleColumns & TableColumns.Number) != 0) headers.Add("Number");
            if ((visibleColumns & TableColumns.Duration) != 0) headers.Add("Duration");
            if ((visibleColumns & TableColumns.FileName) != 0) headers.Add("File Name");

            if (headers.Count == 0) headers.Add("Title");

            var table = new ConsoleTable(headers.ToArray());

            int i = 0;
            foreach (var song in playlist) // eilutes pridejimas
            {
                i++;
                var row = new List<Object>();

                row.Add(i);
                if ((visibleColumns & TableColumns.Title) != 0) row.Add(song.ToString("T", null));
                if ((visibleColumns & TableColumns.Artist) != 0) row.Add(song.ToString("A", null));
                if ((visibleColumns & TableColumns.Album) != 0) row.Add(song.ToString("AL", null));
                if ((visibleColumns & TableColumns.Year) != 0) row.Add(song.ToString("Y", null));
                if ((visibleColumns & TableColumns.Number) != 0) row.Add(song.ToString("N", null));
                if ((visibleColumns & TableColumns.Duration) != 0) row.Add(song.ToString("D", null));
                if ((visibleColumns & TableColumns.FileName) != 0) row.Add(song.ToString("F", null));

                table.AddRow(row.ToArray());
            }

            //table.Write();
            table.Write(Format.MarkDown);

            Console.WriteLine($"\nTotal duration: {playlist.TotalDuration().ToStandardTimeFormat()}");
        }
    }
}
