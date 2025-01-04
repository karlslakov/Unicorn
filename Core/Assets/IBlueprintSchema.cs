using System.Text.Json;

namespace Unicorn
{
    public interface IBlueprintSchema
    {
        void Parse(JsonElement json, ILoadtimeDependencyHolder deps);
        void ApplyToEntity(EntityId entity, IRuntimeDependencyHolder deps);
    }
}
