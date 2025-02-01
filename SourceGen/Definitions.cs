namespace SourceGen
{
    public enum DefinitionType
    {
        Component,
        Struct,
        IdType,
        Asset,
        Enum
    }

    public struct TypeDefinition
    {
        public string Name;
        public DefinitionType Type;
        public FieldDefinition[] Fields;
        public Options Options;
    }

    public enum FieldType
    {
        Int,
        Fix64,
        Bool,
        Entity,
        EnumValue,
        TagSet,
        UserDefined
    }
    public struct FieldDefinition
    {
        public string Name;
        public FieldType Type;
        public string? TypeName;

        public string GetFieldCS()
        {
            switch (Type)
            {
                case FieldType.Int: return "int";
                case FieldType.Fix64: return "Fix64";
                case FieldType.Bool: return "bool";
                case FieldType.Entity: return "EntityId";
                case FieldType.TagSet: return "TagSet";
                case FieldType.EnumValue: return Name;
                case FieldType.UserDefined: return TypeName;
            }
            throw new Exception("Unknown field type");
        }
    }
}
