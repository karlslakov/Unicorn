using Godot;

namespace Unicorn
{
    public class AssetDatabase
    {
        private Dictionary<StringID, IAsset> _assets;
        private Dictionary<Type, IAsset> _singletons;

#if DEBUG
        [DependencyFlag]
        private StringRegistry _stringRegistry;
#endif

        public AssetDatabase()
        {
            _assets = new Dictionary<StringID, IAsset>();
            _singletons = new Dictionary<Type, IAsset>();
        }

        public bool HasAsset(StringID name)
        {
            return _assets.ContainsKey(name);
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
#if DEBUG
            if (!_assets.ContainsKey(name))
            {
                throw new Exception($"Missing asset {_stringRegistry.GetString(name)}");
            }
#endif
            return _assets[name] as T;
        }

        public T GetSingleton<T>() where T : class, IAsset
        {
#if DEBUG
            if (!_singletons.ContainsKey(typeof(T)))
            {
                throw new Exception($"Missing singleton {typeof(T).Name}");
            }
#endif
            return _singletons[typeof(T)] as T;
        }

        public IEnumerable<IAsset> GetSingletons()
        {
            return _singletons.Values;
        }

        // slow! for loading use only
        public IEnumerable<T> FindAssetsOfType<T>() where T : IAsset
        {
            foreach (var asset in _assets)
            {
                if (asset.Value is T asT)
                {
                    yield return asT;
                }
            }
        }
    }
}
