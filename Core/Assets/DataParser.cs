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

                string name = Path.GetFileNameWithoutExtension(file);// jsonElement.GetProperty("name").GetString();
                StringID nameID = stringRegistry.GetId(name);
                string assetType = jsonElement.GetProperty("asset_type").GetString();

                IAsset asset = AssetFactories.CreateAsset(assetType);
                asset.AssetNameID = nameID;
                asset.Parse(jsonElement, stringRegistry);

                if (asset.IsSingleton)
                {
                    assetDatabase.AddSingleton(asset);
                }
                else
                {
#if DEBUG
                    if (assetDatabase.HasAsset(nameID))
                    {
                        throw new Exception($"Duplicate asset {stringRegistry.GetString(nameID)}");
                    }
#endif
                    assetDatabase.AddAsset(nameID, asset);
                }
            }
        }
    }
}