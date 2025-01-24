namespace Unicorn
{
    public interface ILoadtimeDependencyHolder
    {
        TagRegistry TagRegistry { get; }
        AssetDatabase Assets { get; }
    }
}
