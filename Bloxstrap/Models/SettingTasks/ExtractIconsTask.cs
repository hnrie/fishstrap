namespace Bloxstrap.Models.SettingTasks
{
    public class ExtractIconsTask : BoolBaseTask
    {
        private string _path => Path.Combine(Paths.Base, Strings.Paths_Icons);

        public ExtractIconsTask() : base("ExtractIcons")
        {
            OriginalState = Directory.Exists(_path);
        }

        public override void Execute()
        {
            if (NewState)
            {
                Directory.CreateDirectory(_path);

                foreach (var icon in BootstrapperIconEx.Selections)
                {
                    if (icon is BootstrapperIcon.IconCustom or BootstrapperIcon.IconBloxstrapClassic)
                        continue;

                    string path = Path.Combine(_path, $"{icon}.ico");
                    Filesystem.AssertReadOnly(path);
                    using var image = icon.GetIcon();
                    using var stream = File.Create(path);
                    image.Save(stream);
                }
            }
            else if (Directory.Exists(_path))
            {
                Directory.Delete(_path, true);
            }

            OriginalState = NewState;
        }
    }
}
