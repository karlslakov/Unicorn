using System.Text.Json;

namespace Unicorn
{
    public interface IBlueprintSchema
    {
        void Parse(JsonElement json, StringRegistry stringRegistry);
        void ApplyToEntity(Entity entity);
    }
}
