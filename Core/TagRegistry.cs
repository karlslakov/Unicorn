using System.Text.Json;

namespace Unicorn
{
    public class TagRegistry
    {
        private List<string> _strings;
        private List<HashSet<TagID>> _sets;

        private HashSet<TagID> _scratchpad;

        public TagRegistry()
        {
            _strings = new List<string>();
            _sets = new List<HashSet<TagID>>();
            _strings.Add("Invalid String");
            _sets.Add(new HashSet<TagID>());

            _scratchpad = new HashSet<TagID>();
        }

        public TagID GetId(string str)
        {
            int i;
            for (i = 0; i < _strings.Count; i++)
            {
                if (_strings[i] == str)
                    return new TagID { Id = (uint)i };
            }
            _strings.Add(str);
            return new TagID { Id = (uint)i };
        }

        public string GetTag(TagID id)
        {
            if (id.Id < _strings.Count) return _strings[(int)id.Id];
            throw new Exception(string.Format("Missing string id {0}", id));
        }

        public TagSetID GetId(IEnumerable<TagID> strings)
        {
            int i;
            for (i = 0; i < _sets.Count; i++)
            {
                if (_sets[i].SetEquals(strings))
                    return new TagSetID { Id = (uint)i };
            }
            _sets.Add(new HashSet<TagID>(strings));
            return new TagSetID { Id = (uint)i };
        }

        public TagSetID LoadId(JsonElement element)
        {
            return GetId(element.EnumerateArray().Select(x => GetId(x.GetString())));
        }

        private HashSet<TagID> _getSet(TagSetID id)
        {
            if (id.Id < _sets.Count) return _sets[(int)id.Id];
            throw new Exception(string.Format("Missing set id {0}", id));
        }

        public bool Contains(TagSetID setId, TagID stringId)
        {
            return _getSet(setId).Contains(stringId);
        }

        public bool IsSubset(TagSetID a, TagSetID b)
        {
            return _getSet(a).IsSubsetOf(_getSet(b));
        }

        public bool Intersects(TagSetID a, TagSetID b)
        {
            _scratchpad.UnionWith(_getSet(a));
            _scratchpad.IntersectWith(_getSet(b));
            bool res = _scratchpad.Count > 0;
            _scratchpad.Clear();
            return res;
        }

        public TagSetID Union(TagSetID a, TagSetID b)
        {
            var setA = _getSet(a);
            var setB = _getSet(b);

            if (setA.IsSubsetOf(setB)) return b;
            if (setB.IsSubsetOf(setA)) return a;

            _scratchpad.UnionWith(setA);
            _scratchpad.UnionWith(setB);
            TagSetID id = GetId(_scratchpad);
            _scratchpad.Clear();
            return id;
        }

        public TagSetID Union(TagSetID a, TagID b)
        {
            var setA = _getSet(a);
            if (setA.Contains(b))
                return a;

            _scratchpad.UnionWith(setA);
            _scratchpad.Add(b);
            TagSetID id = GetId(_scratchpad);
            _scratchpad.Clear();
            return id;
        }

        public IEnumerable<TagID> GetIds(TagSetID set)
        {
            var setA = _getSet(set);
            return setA;
        }
    }
}
