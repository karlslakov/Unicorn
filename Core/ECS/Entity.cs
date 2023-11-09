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

        public void AddComponent<T>(in T item = default) where T : unmanaged, IComponent
        {
            _registry.AddComponent(Id, item);
        }
    }
}
