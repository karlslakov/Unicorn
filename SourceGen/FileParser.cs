using System.Text;

namespace SourceGen
{
    public class FileParser
    {
        private string _fileName;
        private string _text;
        private Manager _manager;

        private int _index;
        private int _line;
        private int _lineStart;

        public int Len
        {
            get { return _text.Length; }
        }

        public FileParser(Manager manager)
        {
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
                    case "enum":
                        ParseEnum();
                        break;
                    case "struct":
                        ParseStruct();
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
        }

        public void ParseStruct()
        {
            Try(ProgressWhiteSpace(), "Expected struct definition");
            Try(char.IsLetter(Peek()), "Struct name must start with letter");

            string name = ProgressWord();

            Try(ProgressWhiteSpace(), "Expected struct definition");

            Options options = new Options();
            if (Peek() == '[')
            {
                options.Parse(this);
                Try(ProgressWhiteSpace(), "Expected struct definition");
            }

            Try(ProgressSpecific('{'), "Expected struct definition");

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
                Type = DefinitionType.Struct,
                Options = options
            });
        }

        public void ParseIdType()
        {
            Try(ProgressWhiteSpace(), "Expected idtype name");
            Try(char.IsLetter(Peek()), "idtype name must start with letter");

            string name = ProgressWord();
            ProgressSpecific(';');
            _manager.Definitions.Add(name, new TypeDefinition { Fields = null, Name = name, Type = DefinitionType.IdType });
        }

        public void ParseAsset()
        {
            Try(ProgressWhiteSpace(), "Expected asset name");

            Options options = new Options();
            if (Peek() == '[')
            {
                options.Parse(this);
                Try(ProgressWhiteSpace(), "Expected asset name");
            }

            Try(char.IsLetter(Peek()), "asset name must start with letter");            

            string name = ProgressWord();
            ProgressSpecific(';');
            _manager.Definitions.Add(name, new TypeDefinition { Fields = null, Name = name, Type = DefinitionType.Asset, Options = options });
        }

        public void ParseEnum()
        {
            Try(ProgressWhiteSpace(), "Expected enum name");
            Try(char.IsLetter(Peek()), "Enum name must start with letter");

            string name = ProgressWord();

            Try(ProgressWhiteSpace(), "Expected enum definition");
            Try(ProgressSpecific('{'), "Expected enum definition");

            List<FieldDefinition> fields = new List<FieldDefinition>();
            while (ProgressWhiteSpace())
            {
                if (Peek() == '}')
                {
                    _index++;
                    break;
                }

                string entryName = ProgressWord();

                ProgressSpecific(';');

                fields.Add(new FieldDefinition { Name = entryName, Type = FieldType.EnumValue, TypeName = null });
            }
            _manager.Definitions.Add(name, new TypeDefinition { Fields = fields.ToArray(), Name = name, Type = DefinitionType.Enum });
        }
    }
}

