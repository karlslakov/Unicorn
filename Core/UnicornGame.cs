using System.Reflection;

namespace Unicorn
{
    public struct UnicornSettings
    {
        public int MaxEntities;
    }
    // broken now
    public class UnicornGame
    {
        private static bool _staticInitializersCalled = false;

        private EntityRegistry _registry;
        private ServiceContainer _dependencies;
        private SystemsContainer _systems;
        private TagRegistry _stringRegistry;
        private AssetDatabase _assetDatabase;
        private TimeService _timeService;

        public UnicornGame(UnicornSettings settings)
        {
            if (!_staticInitializersCalled)
            {
                Type[] initializers = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(x => x.GetTypes())
                .Where(x => x.Name == "UnicornInitializer").ToArray();

                foreach (Type type in initializers)
                {
                    MethodInfo? init = type.GetMethod("Init", BindingFlags.Static | BindingFlags.Public);
                    init?.Invoke(null, null);
                }
                _staticInitializersCalled = true;
            }

            _registry = new EntityRegistry(settings.MaxEntities);
            _dependencies = new ServiceContainer();
            _systems = new SystemsContainer();
            _stringRegistry = new TagRegistry();
            _assetDatabase = new AssetDatabase();
            _timeService = new TimeService();

            _dependencies.RegisterService(_registry);
            _dependencies.RegisterService(_stringRegistry);
            _dependencies.RegisterService(_assetDatabase);
            _dependencies.RegisterService(_timeService);
        }

        public void Initialize()
        {
            foreach (var singletonAsset in _assetDatabase.GetSingletons())
            {
                _dependencies.RegisterService(singletonAsset, singletonAsset.GetType());
            }


            _dependencies.Init();

            _systems.Setup();

        }

        public void LoadData(string path)
        {
            //DataParser.LoadAll(path, _assetDatabase, _stringRegistry);
        }

        public void RegisterDependency<T>(T dep)
        {
            _dependencies.RegisterService(dep);
        }

        public void RegisterSystem<T>(T system) where T : SystemBase
        {
            _systems.RegisterSystem(system);
            _dependencies.RegisterService(system);
        }

        public void Start()
        {
            _dependencies.Start();
            _systems.OnStart();
        }

        public void Tick(Fix64 deltatime)
        {
            _timeService.DeltaTime = deltatime;
            _systems.Tick();
        }

    }
}
