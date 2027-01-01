namespace Bloxstrap.Models.Entities
{
    public class ModPresetFileData
    {
        private readonly string _filePath;
        private readonly string _resource;

        public string FullFilePath => Path.Combine(Paths.Modifications, _filePath);

        public ModPresetFileData(string contentPath, string resource)
        {
            _filePath = contentPath;
            _resource = resource;
        }

        public bool Matches()
        {
            string path = FullFilePath;
            if (!File.Exists(path))
                return false;

            using var stream = Resource.GetStream(_resource);
            return Filesystem.FilesEqual(stream, path);
        }

        public void Install()
        {
            string path = FullFilePath;
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            Filesystem.AssertReadOnly(path);

            using var resource = Resource.GetStream(_resource);
            using var file = File.Create(path);
            resource.CopyTo(file);
        }
    }
}
