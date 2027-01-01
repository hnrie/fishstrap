using System.Resources;

namespace Bloxstrap.Extensions
{
    static class ResourceManagerEx
    {
        public static string GetStringSafe(this ResourceManager manager, string name) =>
            manager.GetString(name, Locale.CurrentCulture) ?? Strings.Common_Unknown;
    }
}
