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

        public Entity CreateEntity(EntityRegistry registry)
        {
            EntityId id = registry.CreateEntity();
            Entity entity = registry.Get(id);
            foreach (IBlueprintSchema schema in _schemas)
            {
                schema.ApplyToEntity(entity);
            }
            entity.AddComponent(new BlueprintComponent { BlueprintName = AssetNameID });
            return entity;
        }

        public override void Parse(JsonElement json, StringRegistry stringRegistry)
        {
            JsonElement.ObjectEnumerator elements = json.GetProperty("components").EnumerateObject();            
            foreach (JsonProperty property in elements)
            {
                string name = property.Name;
                JsonElement value = property.Value;

                IBlueprintSchema schema = BlueprintSchemaFactories.GetSchema(name);

                schema.Parse(value, stringRegistry);
                _schemas.Add(schema);
            }
        }
    }
}
