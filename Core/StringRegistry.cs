using System.Net.Http.Headers;
using System.Text.Json;

namespace Unicorn
{
    public class StringRegistry
    {
        private List<string> _strings;
        private List<HashSet<StringID>> _sets;

        private HashSet<StringID> _scratchpad;

        public StringRegistry()
        {
            _strings = new List<string>();
            _sets = new List<HashSet<StringID>>();
            _strings.Add("Invalid String");
            _sets.Add(new HashSet<StringID>());

            _scratchpad = new HashSet<StringID>();
        }

        public StringID GetId(string str)
        {
            int i;
            for (i = 0; i < _strings.Count; i++)
            {
                if (_strings[i] == str)
                    return new StringID { Id = (uint)i };
            }
            _strings.Add(str);
            return new StringID { Id = (uint)i };
        }

        public string GetString(StringID id)
        {
            if (id.Id < _strings.Count) return _strings[(int)id.Id];
            throw new Exception(string.Format("Missing string id {0}", id));
        }

        public StringSetID GetId(IEnumerable<StringID> strings)
        {
            int i;
            for (i = 0; i < _sets.Count; i++)
            {
                if (_sets[i].SetEquals(strings))
                    return new StringSetID { Id = (uint)i };
            }
            _sets.Add(new HashSet<StringID>(strings));
            return new StringSetID { Id = (uint)i };
        }

        public StringSetID LoadId(JsonElement element)
        {
            return GetId(element.EnumerateArray().Select(x => GetId(x.GetString())));
        }

        private HashSet<StringID> _getSet(StringSetID id)
        {
            if (id.Id < _sets.Count) return _sets[(int)id.Id];
            throw new Exception(string.Format("Missing set id {0}", id));
        }

        public bool Contains(StringSetID setId, StringID stringId)
        {
            return _getSet(setId).Contains(stringId);
        }

        public bool IsSubset(StringSetID a, StringSetID b)
        {
            return _getSet(a).IsSubsetOf(_getSet(b));
        }

        public bool Intersects(StringSetID a, StringSetID b)
        {
            _scratchpad.UnionWith(_getSet(a));
            _scratchpad.IntersectWith(_getSet(b));
            bool res = _scratchpad.Count > 0;
            _scratchpad.Clear();
            return res;
        }

        public StringSetID Union(StringSetID a, StringSetID b)
        {
            var setA = _getSet(a);
            var setB = _getSet(b);

            if (setA.IsSubsetOf(setB)) return b;
            if (setB.IsSubsetOf(setA)) return a;

            _scratchpad.UnionWith(setA);
            _scratchpad.UnionWith(setB);
            StringSetID id = GetId(_scratchpad);
            _scratchpad.Clear();
            return id;
        }

        public StringSetID Union(StringSetID a, StringID b)
        {
            var setA = _getSet(a);
            if (setA.Contains(b))
                return a;

            _scratchpad.UnionWith(setA);
            _scratchpad.Add(b);
            StringSetID id = GetId(_scratchpad);
            _scratchpad.Clear();
            return id;
        }

        public IEnumerable<StringID> GetIds(StringSetID set)
        {
            var setA = _getSet(set);
            return setA;
        }
    }
}
