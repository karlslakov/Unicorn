namespace Unicorn
{
    public class SystemsContainer : SystemBase
    {
        private List<SystemBase> _systems;

        public SystemsContainer()
        {
            _systems = new List<SystemBase>();
        }

        public void RegisterSystem(SystemBase system)
        {
            _systems.Add(system);
        }

        public override void Setup()
        {
            foreach (SystemBase system in _systems)
            {
                system.Setup();
            }
        }

        public override void OnStart()
        {
            foreach (SystemBase system in _systems)
            {
                system.OnStart();
            }
        }

        public override void Tick()
        {
            foreach (SystemBase system in _systems)
            {
                system.Tick();
            }
        }
    }
}
