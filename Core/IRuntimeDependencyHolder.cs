namespace Unicorn
{
    public interface IRuntimeDependencyHolder : ILoadtimeDependencyHolder
    {
        EntityRegistry Registry { get; }
        T GetService<T>();
    }
}
