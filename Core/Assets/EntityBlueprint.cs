using System.Text.Json;

namespace Unicorn
{
    public partial class EntityBlueprint
    {
        private List<IBlueprintSchema> _schemas;

        public EntityBlueprint()
        {
            _schemas = new List<IBlueprintSchema>();
        }

        public bool TryFindSchema<T>(out T outSchema) where T : IBlueprintSchema
        {
            foreach (var schema in _schemas)
            {
                if (schema is T asT)
                {
                    outSchema = asT;
                    return true;
                }
            }

            outSchema = default;
            return false;
        }

        public EntityId CreateEntity(IRuntimeDependencyHolder deps)
        {
            EntityId entity = deps.Registry.CreateEntity();
            foreach (IBlueprintSchema schema in _schemas)
            {
                schema.ApplyToEntity(entity, deps);
            }
            deps.Registry.AddComponent(entity, new BlueprintComponent { BlueprintID = AssetID });
            return entity;
        }

        public override void Parse(JsonElement json, ILoadtimeDependencyHolder deps)
        {
            JsonElement.ObjectEnumerator elements = json.GetProperty("components").EnumerateObject();            
            foreach (JsonProperty property in elements)
            {
                string name = property.Name;
                JsonElement value = property.Value;

                IBlueprintSchema schema = BlueprintSchemaFactories.GetSchema(name);

                schema.Parse(value, deps);
                _schemas.Add(schema);
            }
        }
    }
}
