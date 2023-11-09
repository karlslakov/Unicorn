using System.Text.Json;

namespace Unicorn
{
    public interface IAsset
    {
        void Parse(JsonElement json, StringRegistry stringRegistry);
    }
}
