using Godot;

namespace Unicorn
{
    public class AssetDatabase
    {
        private List<IAsset> _assets;
        private Dictionary<Type, IAsset> _singletons;
        private List<string> _assetNames;

        public AssetDatabase()
        {
            _singletons = new Dictionary<Type, IAsset>();
            _assets = new List<IAsset>();
            _assetNames = new List<string>();

            _assetNames.Add("Invalid AssetID");
            _assets.Add(null);
        }

        public AssetID GetId(string name)
        {
            int i;
            for (i = 0; i < _assetNames.Count; i++)
            {
                if (_assetNames[i] == name)
                    return new AssetID { Id = (uint)i };
            }
            _assets.Add(null); // keep assets and assetNames in sync
            _assetNames.Add(name);
            return new AssetID { Id = (uint)i };
        }

        public string GetAssetName(AssetID id)
        {
            if (!HasAsset(id))
                throw new Exception($"Missing asset for id {id.Id}");
            
            return _assetNames[(int)id.Id];
        }


        public bool HasAsset(AssetID id)
        {
            if (id.Id == 0 || id.Id >= _assets.Count)
                return false;
            return _assets[(int)id.Id] != null;
        }

        public void AddAsset(string name, IAsset asset)
        {
            AddAsset(GetId(name), asset);
        }

        public void AddAsset(AssetID id, IAsset asset)
        {
            _assets[(int)id.Id] = asset;
        }

        public void AddSingleton(IAsset asset)
        {
            _singletons.Add(asset.GetType(), asset);
        }

        public T GetAsset<T>(AssetID id) where T : class, IAsset
        {
#if DEBUG
            if (!HasAsset(id))
            {
                throw new Exception($"Missing asset {GetAssetName(id)}");
            }
#endif
            return _assets[(int)id.Id] as T;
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
                if (asset is T asT)
                {
                    yield return asT;
                }
            }
        }
    }
}
