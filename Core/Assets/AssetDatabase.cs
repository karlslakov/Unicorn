namespace Unicorn
{
    public class AssetDatabase
    {
        private Dictionary<StringID, IAsset> _assets;
        private Dictionary<Type, IAsset> _singletons;

        public AssetDatabase()
        {
            _assets = new Dictionary<StringID, IAsset>();
            _singletons = new Dictionary<Type, IAsset>();
        }

        public void AddAsset(StringID name, IAsset asset)
        {
            _assets.Add(name, asset);
        }

        public void AddSingleton(IAsset asset)
        {
            _singletons.Add(asset.GetType(), asset);
        }

        public T GetAsset<T>(StringID name) where T : class, IAsset
        {
            return _assets[name] as T;
        }

        public T GetSingleton<T>() where T : class, IAsset
        {
            return _singletons[typeof(T)] as T;
        }

        public IEnumerable<IAsset> GetSingletons()
        {
            return _singletons.Values;
        }
    }
}
