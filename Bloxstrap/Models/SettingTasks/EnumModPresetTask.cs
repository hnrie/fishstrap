using Bloxstrap.Models.Entities;
using Bloxstrap.Models.SettingTasks.Base;

namespace Bloxstrap.Models.SettingTasks
{
    public class EnumModPresetTask<T> : EnumBaseTask<T> where T : struct, Enum
    {
        private readonly Dictionary<T, List<ModPresetFileData>> _fileDataMap = new();

        public EnumModPresetTask(string name, Dictionary<T, Dictionary<string, string>> map) : base("ModPreset", name)
        {
            foreach (var enumPair in map)
            {
                var files = new List<ModPresetFileData>();

                foreach (var resourcePair in enumPair.Value)
                {
                    var data = new ModPresetFileData(resourcePair.Key, resourcePair.Value);

                    if (OriginalState.Equals(default(T)) && data.Matches())
                        OriginalState = enumPair.Key;

                    files.Add(data);
                }

                _fileDataMap[enumPair.Key] = files;
            }
        }

        public override void Execute()
        {
            if (!NewState.Equals(default(T)))
            {
                foreach (var data in _fileDataMap[NewState])
                {
                    if (!data.Matches())
                        data.Install();
                }
            }
            else
            {
                foreach (var data in _fileDataMap.First().Value)
                {
                    Filesystem.AssertReadOnly(data.FullFilePath);
                    File.Delete(data.FullFilePath);
                }
            }

            OriginalState = NewState;
        }
    }
}
