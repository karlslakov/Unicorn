using System.Text;

namespace SourceGen
{
    public class FileParser
    {
        private string _fileName;
        private string _text;
        private StringBuilder _out;
        private Manager _manager;

        private int _index;
        private int _line;
        private int _lineStart;

        public int Len
        {
            get { return _text.Length; }
        }

        public FileParser(StringBuilder output, Manager manager)
        {
            _out = output;
            _manager = manager;
        }

        public void Try(bool cond, string msg)
        {
            if (!cond)
            {
                throw new Exception(string.Format("Failed to parse {0} at line {1} col {2}. {3}", _fileName, _line, _index - _lineStart, msg));
            }
        }

        public bool OnWord()
        {
            return char.IsLetterOrDigit(Peek());
        }

        public char Peek()
        {
            return _text[_index];
        }

        public void AdvanceOne()
        {
            ++_index;
        }

        public bool ProgressWhiteSpace()
        {
            while (_index < Len)
            {
                char peek = _text[_index];
                if (peek == '\n')
                {
                    _line++;
                    _lineStart = ++_index;
                    continue;
                }
                else if (char.IsWhiteSpace(peek))
                {
                    _index++;
                    continue;
                }

                return true;
            }

            return false;
        }

        public string ProgressWord()
        {
            int start;
            for (start = _index; _index < Len && OnWord(); _index++) ;
            return _text.Substring(start, _index - start);
        }

        public bool ProgressSpecific(char c)
        {
            Try(Peek() == c, string.Format("Expected {0}", c));

            _index++;
            return _index < Len;
        }

        public void ParseAll(string text, string fileName)
        {
            _fileName = fileName;
            _text = text;
            _index = 0;
            _line = 0;
            _lineStart = 0;

            while (ProgressWhiteSpace())
            {
                string word = ProgressWord();
                switch (word)
                {
                    case "component":
                        ParseComponent();
                        break;
                    case "idtype":
                        ParseIdType();
                        break;
                    case "asset":
                        ParseAsset();
                        break;
                    default:
                        throw new Exception(string.Format("Failed to recognize word {0}", word));

                }
            }
        }

        public void ParseComponent()
        {
            Try(ProgressWhiteSpace(), "Expected component definition");
            Try(char.IsLetter(Peek()), "Component name must start with letter");

            string name = ProgressWord();

            Try(ProgressWhiteSpace(), "Expected component definition");

            Options options = new Options();
            if (Peek() == '[')
            {
                options.Parse(this);
                Try(ProgressWhiteSpace(), "Expected component definition");
            }

            Try(ProgressSpecific('{'), "Expected component definition");

            List<FieldDefinition> fields = new List<FieldDefinition>();

            while (ProgressWhiteSpace())
            {
                if (Peek() == '}')
                {
                    _index++;
                    break;
                }

                string type = ProgressWord();

                ProgressWhiteSpace();

                string fieldName = ProgressWord();

                ProgressSpecific(';');

                FieldDefinition definition = new FieldDefinition { Name = fieldName };
                if (!Enum.TryParse<FieldType>(type, out var fieldType))
                {
                    definition.Type = FieldType.UserDefined;
                    definition.TypeName = type;
                }
                else
                {
                    Try(fieldType != FieldType.UserDefined, "UserDefined is a reserved keyword");

                    definition.Type = fieldType;
                }

                fields.Add(definition);
            }

            _manager.Definitions.Add(name, new TypeDefinition
            {
                Name = name,
                Fields = fields.ToArray(),
                Type = DefinitionType.Component,
                Options = options
            });

            _out.AppendLine($@"    public unsafe partial struct {name} : IComponent");
            _out.AppendLine("    {");

            foreach (FieldDefinition field in fields)
            {
                _out.AppendLine($@"        public {field.GetFieldCS()} {field.Name};");
            }

            _out.AppendLine($@"        public void Serialize(ISerializer serializer)");
            _out.AppendLine("        {");
            foreach (FieldDefinition field in fields)
            {
                if (field.Type == FieldType.UserDefined)
                {
                    _out.AppendLine($@"            {field.Name}.Serialize(serializer);");
                    continue;
                }

                _out.AppendLine($@"            serializer.Serialize(ref {field.Name});");
            }
            _out.AppendLine("        }");

            _out.AppendLine("    }");

            if (options.HasBlueprint)
            {
                string componentFieldName = Utils.ToPrivateFieldName(name);
                _out.AppendLine($@"    public partial class {name}Blueprint : IBlueprintSchema
    {{
        private {name} {componentFieldName};
    
        public void Parse(JsonElement json, StringRegistry stringRegistry)
        {{");
                foreach (FieldDefinition field in fields)
                {
                    _out.AppendLine(GetJsonParsingStatementFor($"            {componentFieldName}", "json", field));
                }
                _out.AppendLine($@"        }}
        public void ApplyToEntity(Entity entity)
        {{
            entity.AddComponent({componentFieldName});
        }}
    }}");
            }
        }

        public string GetJsonParsingStatementFor(string basepath, string elementName, FieldDefinition field)
        {
            string getProperty = $"{elementName}.GetProperty(\"{Utils.ToSnakeCase(field.Name)}\")";
            switch (field.Type)
            {
                case FieldType.Int:
                    return $"{basepath}.{field.Name} = {getProperty}.GetInt32();";
                case FieldType.Fix64:
                    return $"{basepath}.{field.Name} = (Fix64){getProperty}.GetDecimal();";
                case FieldType.UserDefined:
                    if (field.TypeName == "StringID")
                    {
                        return $"{basepath}.{field.Name} = stringRegistry.GetId({getProperty}.GetString());";
                    }
                    return "";
                default:
                    throw new Exception();
            }
        }

        public void ParseIdType()
        {
            Try(ProgressWhiteSpace(), "Expected idtype name");
            Try(char.IsLetter(Peek()), "idtype name must start with letter");

            string name = ProgressWord();
            ProgressSpecific(';');
            _manager.Definitions.Add(name, new TypeDefinition { Fields = null, Name = name, Type = DefinitionType.IdType });

            _out.AppendLine($@"    public partial struct {name} : IEquatable<{name}>, ISerializable");
            _out.AppendLine(@"    {");
            _out.AppendLine($@"        public static readonly {name} None = default;");
            _out.AppendLine(@"        public uint Id;");
            _out.AppendLine($@"        public {name}(uint id)");
            _out.AppendLine(@"        {
            Id = id;
        }");
            _out.AppendLine($@"        public {name} Next()");
            _out.AppendLine(@"        {");
            _out.AppendLine($@"            return new {name}(Id + 1);");
            _out.AppendLine(@"        }");
            _out.AppendLine($@"        public bool HasValue()");
            _out.AppendLine(@"        {");
            _out.AppendLine($@"            return Id != 0;");
            _out.AppendLine(@"        }");
            _out.AppendLine($@"        public bool Equals({name} other)
        {{
            return Id == other.Id;
        }}

        public override bool Equals(object obj)
        {{
            if (obj is not {name} other) return false;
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

        public static bool operator ==({name} left, {name} right)
        {{
            return left.Id == right.Id;
        }}

        public static bool operator !=({name} left, {name} right)
        {{
            return left.Id != right.Id;
        }}");
            _out.AppendLine(@"    }");
        }

        public void ParseAsset()
        {
            Try(ProgressWhiteSpace(), "Expected asset name");
            Try(char.IsLetter(Peek()), "asset name must start with letter");

            string name = ProgressWord();
            ProgressSpecific(';');
            _manager.Definitions.Add(name, new TypeDefinition { Fields = null, Name = name, Type = DefinitionType.Asset });

            _out.AppendLine($@"    public class {name}AssetBase : IAsset
    {{
        public StringID AssetNameID {{ get; set; }}
        public virtual void Parse(JsonElement json, StringRegistry stringRegistry)
        {{
        }}
    }}
    public unsafe partial class {name} : {name}AssetBase
    {{
    }}");
        }
    }
}

