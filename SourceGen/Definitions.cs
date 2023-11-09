using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SourceGen
{
    public enum DefinitionType
    {
        Component,
        Struct,
        IdType,
        Asset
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
                case FieldType.UserDefined: return TypeName;
            }
            throw new Exception("Unknown field type");
        }
    }
}
