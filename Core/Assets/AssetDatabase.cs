namespace Unicorn
{
    public class AssetDatabase
    {
        private Dictionary<StringID, IAsset> _assets;

        public AssetDatabase()
        {
            _assets = new Dictionary<StringID, IAsset>();
        }

        public void AddAsset(StringID name, IAsset asset)
        {
            _assets.Add(name, asset);
        }

        public T GetAsset<T>(StringID name) where T : class, IAsset
        {
            return _assets[name] as T;
        }
    }
}
