using System.Text.Json;

namespace Unicorn
{
    public interface IAsset
    {
        public bool IsSingleton { get; }
        public StringID AssetNameID { get; set; }
        public abstract void Parse(JsonElement json, StringRegistry stringRegistry);
    }
}
