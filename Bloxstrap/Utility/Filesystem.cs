using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Bloxstrap.Utility
{
    internal static class Filesystem
    {
        internal static long GetFreeDiskSpace(string path)
        {
            foreach (var drive in DriveInfo.GetDrives())
            {
                // https://github.com/bloxstraplabs/bloxstrap/issues/1648#issuecomment-2192571030
                if (path.ToUpperInvariant().StartsWith(drive.Name))
                    return drive.AvailableFreeSpace;
            }

            return -1;
        }

        internal static bool FilesEqual(string firstPath, string secondPath)
        {
            using var first = File.OpenRead(firstPath);
            return FilesEqual(first, secondPath);
        }

        internal static bool FilesEqual(Stream first, string secondPath)
        {
            using var second = File.OpenRead(secondPath);
            if (first.Length != second.Length)
                return false;

            Span<byte> left = stackalloc byte[4096];
            Span<byte> right = stackalloc byte[4096];
            int count;
            while ((count = first.Read(left)) > 0)
            {
                int offset = 0;
                while (offset < count)
                {
                    int read = second.Read(right[..(count - offset)]);
                    if (read == 0 || !left.Slice(offset, read).SequenceEqual(right[..read]))
                        return false;

                    offset += read;
                }
            }

            return second.Position == second.Length;
        }

        internal static void AssertReadOnly(string filePath)
        {
            var fileInfo = new FileInfo(filePath);

            if (!fileInfo.Exists || !fileInfo.IsReadOnly)
                return;

            fileInfo.IsReadOnly = false;
            App.Logger.WriteLine("Filesystem::AssertReadOnly", $"The following file was set as read-only: {filePath}");
        }

        internal static void AssertReadOnlyDirectory(string directoryPath)
        {
            var directory = new DirectoryInfo(directoryPath) { Attributes = FileAttributes.Normal };

            foreach (var info in directory.GetFileSystemInfos("*", SearchOption.AllDirectories))
                info.Attributes = FileAttributes.Normal;

            App.Logger.WriteLine("Filesystem::AssertReadOnlyDirectory", $"The following directory was set as read-only: {directoryPath}");
        }
    }
}
