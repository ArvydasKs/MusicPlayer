using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlayerCore
{
    public class UnsupportedFileTypeException : Exception
    {
        public string FileName { get; }
        public UnsupportedFileTypeException(string fileName)
            : base($"The file type of '{fileName}' is not supported.")
        {
            FileName = fileName;
        }
    }

    public class PlaylistImportException : Exception
    {
        public string FilePath { get; }
        public PlaylistImportException(string filePath, string message)
            : base($"Failed to import '{filePath}': \n{message}")
        {
            FilePath = filePath;
        }
    }
}
