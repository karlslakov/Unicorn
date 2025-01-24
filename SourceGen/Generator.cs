using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace SourceGen
{
    public class Generator
    {
        private Manager _manager;
        private StringBuilder _out;

        public Generator(Manager manager, StringBuilder @out)
        {
            _manager = manager;
            _out = @out;
        }

        public void GenerateAll()
        {
            foreach (var definition in _manager.Definitions.Values)
            {
                switch (definition.Type)
                {
                    case DefinitionType.Component:
                        GenerateComponent(definition);
                        continue;
                    case DefinitionType.Asset:
                        GenerateAsset(definition);
                        continue;
                    case DefinitionType.IdType:
                        GenerateIdType(definition);
                        continue;
                    case DefinitionType.Enum:
                        GenerateEnum(definition);
                        continue;
                    case DefinitionType.Struct:
                        GenerateStruct(definition);
                        continue;
                    default: throw new Exception("Unknown definition type");
                }
            }
            CreateUnicornInitializer();
        }

        public void GenerateComponent(TypeDefinition definition)
        {
            _out.AppendLine($@"    public unsafe partial struct {definition.Name} : IComponent");
            _out.AppendLine("    {");

            foreach (FieldDefinition field in definition.Fields)
            {
                _out.AppendLine($@"        public {field.GetFieldCS()} {field.Name};");
            }

            _out.AppendLine($@"        public void Serialize(ISerializer serializer)");
            _out.AppendLine("        {");
            foreach (FieldDefinition field in definition.Fields)
            {
                if (field.Type == FieldType.UserDefined || field.Type == FieldType.Entity)
                {
                    _out.AppendLine($@"            {field.Name}.Serialize(serializer);");
                    continue;
                }

                _out.AppendLine($@"            serializer.Serialize(ref {field.Name});");
            }
            _out.AppendLine("        }");

            _out.AppendLine("    }");

            if (definition.Options.HasBlueprint)
            {
                string componentFieldName = Utils.ToPrivateFieldName(definition.Name);
                _out.AppendLine($@"    public partial class {definition.Name}BlueprintBase : IBlueprintSchema
    {{
        protected {definition.Name} {componentFieldName};
    
        public virtual void Parse(JsonElement json, ILoadtimeDependencyHolder deps)
        {{");
                foreach (FieldDefinition field in definition.Fields)
                {
                    _out.AppendLine(GetJsonParsingStatementFor($"            {componentFieldName}", "json", field));
                }
                _out.AppendLine($@"        }}
        public virtual void ApplyToEntity(EntityId entity, IRuntimeDependencyHolder deps)
        {{
            deps.Registry.AddComponent(entity, {componentFieldName});
        }}
    }}
    public partial class {definition.Name}Blueprint : {definition.Name}BlueprintBase {{ }}");
            }
        }

        public void GenerateAsset(TypeDefinition definition)
        {
            if (definition.Options.TryGetOption("inherits", out string inherit))
            {
                _out.AppendLine($@"    public unsafe partial class {definition.Name} : {inherit}
    {{
    }}");
                return;
            }

            _out.AppendLine($@"    public class {definition.Name}AssetBase : IAsset
    {{
        public AssetID AssetID {{ get; set; }}
        public bool IsSingleton {{ get {{ return { definition.Options.IsSingleton.ToString().ToLower() }; }} }}
        public virtual void Parse(JsonElement json, ILoadtimeDependencyHolder deps)
        {{
        }}
    }}
    public unsafe partial class {definition.Name} : {definition.Name}AssetBase
    {{
    }}");
        }

        public void GenerateIdType(TypeDefinition definition)
        {
            _out.AppendLine($@"    public partial struct {definition.Name} : IEquatable<{definition.Name}>, ISerializable");
            _out.AppendLine(@"    {");
            _out.AppendLine($@"        public static readonly {definition.Name} None = default;");
            _out.AppendLine(@"        public uint Id;");
            _out.AppendLine($@"        public {definition.Name}(uint id)");
            _out.AppendLine(@"        {
            Id = id;
        }");
            _out.AppendLine($@"        public {definition.Name} Next()");
            _out.AppendLine(@"        {");
            _out.AppendLine($@"            return new {definition.Name}(Id + 1);");
            _out.AppendLine(@"        }");
            _out.AppendLine($@"        public bool HasValue()");
            _out.AppendLine(@"        {");
            _out.AppendLine($@"            return Id != 0;");
            _out.AppendLine(@"        }");
            _out.AppendLine($@"        public bool Equals({definition.Name} other)
        {{
            return Id == other.Id;
        }}

        public override bool Equals(object obj)
        {{
            if (obj is not {definition.Name} other) return false;
            return Equals(other);
        }}

        public override int GetHashCode()
        {{
            return Id.GetHashCode();
        }}

        public void Serialize(ISerializer serializer)
        {{
            serializer.Serialize(ref Id);
        }}

        public static bool operator ==({definition.Name} left, {definition.Name} right)
        {{
            return left.Id == right.Id;
        }}

        public static bool operator !=({definition.Name} left, {definition.Name} right)
        {{
            return left.Id != right.Id;
        }}");
            _out.AppendLine(@"    }");
        }

        public void GenerateEnum(TypeDefinition definition)
        {
            _out.AppendLine($@"    public enum {definition.Name}
    {{");

            foreach (var field in definition.Fields)
            {
                _out.AppendLine($@"        {field.Name},");
            }


            _out.AppendLine($@"    }}
    public static class {definition.Name}SerializerExtensions
    {{
        public static void Serialize(ref this {definition.Name} val, ISerializer serializer)
        {{
            int x = (int)val;
            serializer.Serialize(ref x);
            val = ({definition.Name})x;
        }}
    }}");

        }

        public void GenerateStruct(TypeDefinition definition)
        {
            _out.AppendLine($@"    public unsafe partial struct {definition.Name}");
            _out.AppendLine("    {");

            foreach (FieldDefinition field in definition.Fields)
            {
                _out.AppendLine($@"        public {field.GetFieldCS()} {field.Name};");
            }

            _out.AppendLine($@"        public void Serialize(ISerializer serializer)");
            _out.AppendLine("        {");
            foreach (FieldDefinition field in definition.Fields)
            {
                if (field.Type == FieldType.UserDefined)
                {
                    _out.AppendLine($@"            {field.Name}.Serialize(serializer);");
                    continue;
                }

                _out.AppendLine($@"            serializer.Serialize(ref {field.Name});");
            }
            _out.AppendLine("        }");

            _out.AppendLine($@"        public static {definition.Name} FromJson(JsonElement json, ILoadtimeDependencyHolder deps)
        {{
            {definition.Name} value;");
            foreach (FieldDefinition field in definition.Fields)
            {
                _out.AppendLine(GetJsonParsingStatementFor($"            value", "json", field));
            }
            _out.AppendLine($@"            return value;
}}");
            _out.AppendLine("    }");
        }

        public void CreateUnicornInitializer()
        {
            _out.AppendLine(@"    public static class UnicornInitializer");
            _out.AppendLine(@"    {");
            _out.AppendLine($@"        public static void Init()");
            _out.AppendLine(@"        {");
            _out.AppendLine(@"            int index = ComponentId.NumComponents;");
            foreach (TypeDefinition typeDefinition in _manager.Definitions.Values)
            {
                if (typeDefinition.Type == DefinitionType.Component)
                {
                    _out.AppendLine($@"            ComponentId<{typeDefinition.Name}>.Initialize(index++);");
                }
            }
            _out.AppendLine($@"            RegisterFactories();
        }}

        private static void RegisterFactories()
        {{");
            foreach (TypeDefinition typeDefinition in _manager.Definitions.Values)
            {
                if (typeDefinition.Type == DefinitionType.Component)
                {
                    if (typeDefinition.Options.HasBlueprint)
                    {
                        _out.AppendLine($@"            BlueprintSchemaFactories.AddFactory(""{Utils.GetComponentJsonKey(typeDefinition.Name)}"", () => new {typeDefinition.Name}Blueprint());");
                    }
                }
                else if (typeDefinition.Type == DefinitionType.Asset)
                {
                    _out.AppendLine($@"            AssetFactories.AddFactory(""{Utils.ToSnakeCase(typeDefinition.Name)}"", () => new {typeDefinition.Name}());");
                }
            }
            _out.AppendLine(@"        }");
            _out.AppendLine(@"    }");
        }

        private string GetJsonParsingStatementFor(string basepath, string elementName, FieldDefinition field)
        {
            string getProperty = $"{elementName}.GetProperty(\"{Utils.ToSnakeCase(field.Name)}\")";
            switch (field.Type)
            {
                case FieldType.Int:
                    return $"{basepath}.{field.Name} = {getProperty}.GetInt32();";
                case FieldType.Fix64:
                    return $"{basepath}.{field.Name} = (Fix64){getProperty}.GetDecimal();";
                case FieldType.Bool:
                    return $"{basepath}.{field.Name} = {getProperty}.GetBoolean();";
                case FieldType.Entity:
                    return $"{basepath}.{field.Name} = EntityId.None;";
                case FieldType.UserDefined:
                    if (field.TypeName == "TagID")
                    {
                        return $"{basepath}.{field.Name} = deps.TagRegistry.GetId({getProperty}.GetString());";
                    }
                    if (field.TypeName == "TagSetID")
                    {
                        return $"{basepath}.{field.Name} = deps.TagRegistry.LoadId({getProperty});";
                    }
                    if (field.TypeName == "AssetID")
                    {
                        return $"{basepath}.{field.Name} = deps.Assets.GetId({getProperty}.GetString());";
                    }
                    TypeDefinition definition = _manager.Definitions[field.TypeName];

                    return GetJsonParsingStatementForUserDefined(definition, basepath, getProperty, field.Name);
                default:
                    throw new Exception();
            }
        }
    
        private string GetJsonParsingStatementForUserDefined(TypeDefinition definition, string basepath, string getProperty, string fieldName)
        {
            switch (definition.Type)
            {
                case DefinitionType.Enum:
                    return $"{basepath}.{fieldName} = Enum.Parse<{definition.Name}>({getProperty}.GetString());";
                case DefinitionType.Struct:
                    return $"{basepath}.{fieldName} = {definition.Name}.FromJson({getProperty}, deps);";
                case DefinitionType.IdType:
                    return $"{basepath}.{fieldName} = new {definition.Name}({getProperty}.GetUInt32());";
                case DefinitionType.Component:
                case DefinitionType.Asset:
                default: throw new Exception();
            }
        }
    }
}
