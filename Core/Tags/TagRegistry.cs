using System.Text.Json;

namespace Unicorn
{
    public class TagRegistry
    {
        private List<string> _strings;

        public TagRegistry()
        {
            _strings = new List<string>();
            _strings.Add("Invalid String");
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
    }

    public static class TagParsingExt
    {
        public static TagSet GetTagSet(this JsonElement json, ILoadtimeDependencyHolder deps)
        {
            TagSet set = new TagSet();
            foreach (var item in json.EnumerateArray())
            {
                set.Add(deps.TagRegistry.GetId(item.GetString()));
            }
            return set;
        }
        public static TagID GetTag(this JsonElement json, ILoadtimeDependencyHolder deps)
        {
            return deps.TagRegistry.GetId(json.GetString());
        }
    }
}
