using System.Text.Json;

namespace Unicorn
{
    public static class DataParser
    {
        public static void LoadAll(string root, AssetDatabase assetDatabase, StringRegistry stringRegistry)
        {
            foreach (var file in Directory.EnumerateFiles(root, "*.json", SearchOption.AllDirectories))
            {
                JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(file));
                
                JsonElement jsonElement = jsonDocument.RootElement;

                string name = jsonElement.GetProperty("name").GetString();
                string assetType = jsonElement.GetProperty("asset_type").GetString();

                IAsset asset = AssetFactories.CreateAsset(assetType);
                asset.Parse(jsonElement, stringRegistry);

                assetDatabase.AddAsset(stringRegistry.GetId(name), asset);
            }
        }
    }
}
