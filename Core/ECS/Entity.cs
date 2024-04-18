namespace Unicorn
{
    public struct Entity
    {
        public EntityId Id;
        private readonly EntityRegistry _registry;

        public Entity(EntityId id, EntityRegistry registry)
        {
            _registry = registry;
            Id = id;
        }

        public void Add<T>(in T item = default) where T : unmanaged, IComponent
        {
            _registry.AddComponent(Id, item);
        }

        public T Get<T>() where T : unmanaged, IComponent
        {
            return _registry.GetComponent<T>(Id);
        }

        public unsafe T* GetPtr<T>() where T : unmanaged, IComponent
        {
            return _registry.GetComponentPtr<T>(Id);
        }

        public unsafe T* GetOrAdd<T>() where T : unmanaged, IComponent
        {
            return _registry.GetOrAddComponent<T>(Id);
        }

        public bool Has<T>() where T : unmanaged, IComponent
        {
            return _registry.HasComponent<T>(Id);
        }
    }
}
