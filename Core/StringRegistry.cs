namespace Unicorn
{
    public class StringRegistry
    {
        private Dictionary<string, StringID> _idLookup;
        private Dictionary<StringID, string> _stringLookup;

        private StringID _nextId;
        public StringID NextId
        {
            get { return _nextId; }
        }

        public StringRegistry()
        {
            _nextId = default(StringID).Next();
            _idLookup = new Dictionary<string, StringID>();
            _stringLookup = new Dictionary<StringID, string>();
        }


        public StringID GetId(string str)
        {
            if (_idLookup.TryGetValue(str, out var value)) return value;
            if (string.IsNullOrWhiteSpace(str)) throw new Exception();
            _idLookup.Add(str, _nextId);
            _stringLookup.Add(_nextId, str);
            StringID id = _nextId;
            _nextId = _nextId.Next();
            return id;
        }

        public string GetString(StringID id)
        {
            if (_stringLookup.TryGetValue(id, out string value)) return value;
            throw new Exception(string.Format("Missing id {0}", id));
        }
    }
}
