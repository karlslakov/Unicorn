using System.Text.Json;

namespace Unicorn
{
    public interface IAsset
    {
        public bool IsSingleton { get; }
        public AssetID AssetID { get; set; }
        public abstract void Parse(JsonElement json, ILoadtimeDependencyHolder dependencies);
    }
}
