using System.Text.Json;

namespace Unicorn
{
    public static class DataParser
    {
        public static void LoadAll(string root, ILoadtimeDependencyHolder dependencies)
        {
            foreach (var file in Directory.EnumerateFiles(root, "*.json", SearchOption.AllDirectories))
            {
                JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(file));
                
                JsonElement jsonElement = jsonDocument.RootElement;

                string name = Path.GetFileNameWithoutExtension(file);// jsonElement.GetProperty("name").GetString();
                AssetID assetID = dependencies.Assets.GetId(name);
                string assetType = jsonElement.GetProperty("asset_type").GetString();

                IAsset asset = AssetFactories.CreateAsset(assetType);
                asset.AssetID = assetID;
                asset.Parse(jsonElement, dependencies);

                if (asset.IsSingleton)
                {
                    dependencies.Assets.AddSingleton(asset);
                }
                else
                {
#if DEBUG
                    if (dependencies.Assets.HasAsset(assetID))
                    {
                        throw new Exception($"Duplicate asset {dependencies.Assets.GetAssetName(assetID)}");
                    }
#endif
                    dependencies.Assets.AddAsset(assetID, asset);
                }
            }
        }
    }
}