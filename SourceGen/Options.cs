namespace SourceGen
{
    public class Options
    {
        private Dictionary<string, string> _options;

        public bool HasBlueprint
        {
            get
            {
                if (!TryGetOption("hasBlueprint", out var value))
                    return true;
                return bool.Parse(value);
            }
        }

        public bool IsSingleton
        {
            get
            {
                if (!TryGetOption("isSingleton", out var value))
                    return false;
                return bool.Parse(value);
            }
        }

        public Options()
        {
            _options = new Dictionary<string, string>();
        }

        public void Parse(FileParser parser)
        {
            parser.Try(parser.ProgressSpecific('['), "Expected options");
            parser.Try(parser.ProgressWhiteSpace(), "Expected options");

            while (parser.Peek() != ']')
            {
                string option = parser.ProgressWord();
                parser.ProgressSpecific(':');
                parser.Try(parser.ProgressWhiteSpace(), "Expected options value");
                string value = parser.ProgressWord();
                _options[option] = value;
                parser.ProgressSpecific(';');
                parser.Try(parser.ProgressWhiteSpace(), "Expected rest of options");
            }

            parser.ProgressSpecific(']');            
        }

        public bool TryGetOption(string option, out string value)
        {
            return _options.TryGetValue(option, out value);
        }

    }
}
