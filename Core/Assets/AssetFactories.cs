namespace Unicorn
{
    public delegate IAsset AssetFactory();
    public static class AssetFactories
    {
        private static Dictionary<string, AssetFactory> _factories;

        static AssetFactories()
        {
            _factories = new Dictionary<string, AssetFactory>();
        }

        public static IAsset CreateAsset(string name)
        {
            if (_factories.TryGetValue(name, out AssetFactory factory))
            {
                return factory();
            }

            throw new Exception($"Found no asset factor for asset {name}");
            
        }

        public static void AddFactory(string name, AssetFactory factory)
        {
            _factories[name] = factory;
        }
    }
}
