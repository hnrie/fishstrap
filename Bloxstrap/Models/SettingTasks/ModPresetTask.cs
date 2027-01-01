using Bloxstrap.Models.Entities;
using Bloxstrap.Models.SettingTasks.Base;

namespace Bloxstrap.Models.SettingTasks
{
    public class ModPresetTask : BoolBaseTask
    {
        private readonly List<ModPresetFileData> _files = new();

        public ModPresetTask(string name, string path, string resource) : this(name, new() {{ path, resource }}) { }

        public ModPresetTask(string name, Dictionary<string, string> pathMap) : base("ModPreset", name)
        {
            foreach (var pair in pathMap)
            {
                var data = new ModPresetFileData(pair.Key, pair.Value);

                if (!OriginalState && data.Matches())
                    OriginalState = true;

                _files.Add(data);
            }
        }

        public override void Execute()
        {
            if (NewState == OriginalState)
                return;

            foreach (var data in _files)
            {
                if (data.Matches() == NewState)
                    continue;

                if (NewState)
                {
                    data.Install();
                }
                else
                {
                    Filesystem.AssertReadOnly(data.FullFilePath);
                    File.Delete(data.FullFilePath);
                }
            }

            OriginalState = NewState;
        }
    }
}
