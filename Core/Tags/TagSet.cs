using System.Collections;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;

namespace Unicorn
{
    [StructLayout(LayoutKind.Explicit, Size = 64)]
    public struct TagSet : ISerializable, IEquatable<TagSet>, IEnumerable<TagID>
    {
        private const int SIZE = 1;

        private static TagSet _all;
        private static bool _initializedAll = false;
        public unsafe static TagSet All
        {
            get
            {
                if (!_initializedAll)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        _all._vals[i] = ulong.MaxValue;
                    }
                    _initializedAll = true;
                }
                return _all;
            }
        }

        public static TagSet None => default;

        [FieldOffset(0)]
        private unsafe fixed ulong _vals[1];

        public bool Empty()
        {
            return this == None;
        }

        public unsafe bool Contains(TagID tag) 
        {
            return Contains((int)tag.Id);
        }

        public unsafe bool Contains(int id)
        {
            ulong mask = 1UL << (id % 64);
            return (_vals[id / 64] & mask) == mask;
        }

        public unsafe void Add(TagID tag)
        {
            Add((int)tag.Id);
        }

        public unsafe void Add(int id)
        {
            _vals[id / 64] |= 1UL << (id % 64);
        }

        public unsafe void Remove(TagID tag)
        {
            Remove((int)tag.Id);
        }
        public unsafe void Remove(int id)
        {
            _vals[id / 64] &= ~(1UL << (id % 64));
        }

        public unsafe bool IsEmpty()
        {
            for (int i = 0; i < SIZE; i++)
            {
                if (_vals[i] != 0UL) return false;
            }
            return true;
        }

        public unsafe void Clear()
        {
            for (int i = 0; i < SIZE; i++)
            {
                _vals[i] = 0UL;
            }
        }

        public unsafe bool Intersects(in TagSet other)
        {
            for (int i = 0; i < SIZE; i++)
            {
                if ((_vals[i] & other._vals[i]) != 0UL)
                    return true;
            }
            return false;
        }

        public unsafe bool SupersetOf(in TagSet other)
        {
            for (int i = 0; i < SIZE; i++)
            {
                if ((_vals[i] & other._vals[i]) != other._vals[i])
                    return false;
            }
            return true;
        }

        public unsafe bool SubsetOf(in TagSet other)
        {
            for (int i = 0; i < SIZE; i++)
            {
                if ((_vals[i] & other._vals[i]) != _vals[i])
                    return false;
            }
            return true;
        }

        public unsafe TagSet UnionWith(in TagSet other)
        {
            TagSet ret = default;
            for (int i = 0; i < SIZE; i++)
            {
                ret._vals[i] = _vals[i] | other._vals[i];
            }
            return ret;
        }

        public unsafe void Serialize(ISerializer serialzier)
        {
            for (int i = 0; i < SIZE; i++)
            {
                serialzier.Serialize(ref _vals[i]);
            }
        }

        public unsafe bool Equals(TagSet other)
        {
            for (int i = 0; i < SIZE; i++)
            {
                if (_vals[i] != other._vals[i])
                    return false;
            }
            return true;
        }

        public override bool Equals(object obj)
        {
            return obj is TagSet && Equals((TagSet)obj);
        }

        public override unsafe int GetHashCode()
        {
            return HashCode.Combine(_vals[0]);
        }

        public static bool operator ==(TagSet lhs, TagSet rhs)
        {
            return lhs.Equals(rhs);
        }
        public static bool operator !=(TagSet lhs, TagSet rhs)
        {
            return !lhs.Equals(rhs);
        }

        public TagSetEnumerator EnumerateTags()
        {
            return new TagSetEnumerator(this);
        }

        public IEnumerator<TagID> GetEnumerator()
        {
            return new TagSetEnumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new TagSetEnumerator(this);
        }

        public struct TagSetEnumerator : IEnumerator<TagID>
        {
            private TagSet _set;
            private int _id;

            public TagSetEnumerator(TagSet set)
            {
                _set = set;
                _id = 0;
            }

            public TagID Current => new TagID((uint)_id);

            object IEnumerator.Current => Current;

            public void Dispose()
            {
                
            }

            public bool MoveNext()
            {
                do
                {
                    _id++;
                    if (_set.Contains(_id))
                        return true;
                }
                while (_id < SIZE * 64);
                return false;
            }

            public void Reset()
            {
                _id = 0;
            }
        }

    }
}
