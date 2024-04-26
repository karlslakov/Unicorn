using System.Runtime.InteropServices;

namespace Unicorn
{
    [StructLayout(LayoutKind.Explicit, Size = 256)]
    public struct ComponentSet : ISerializable
    {
        private static ComponentSet _all;
        private static bool _initializedAll = false;
        public unsafe static ComponentSet All {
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

        public static ComponentSet None => default;

        [FieldOffset(0)]
        private unsafe fixed ulong _vals[4];

        public unsafe bool Contains<T>() where T : unmanaged, IComponent
        {
            return Contains(ComponentId<T>.Id);
        }

        public unsafe bool Contains(int id)
        {
            ulong mask = 1UL << (id % 64);
            return (_vals[id / 64] & mask) == mask;
        }

        public unsafe void Add<T>() where T : unmanaged, IComponent
        {
            Add(ComponentId<T>.Id);
        }

        public unsafe void Add(int id)
        {
            _vals[id / 64] |= 1UL << (id % 64);
        }

        public unsafe void Remove<T>() where T : unmanaged, IComponent
        {
            Remove(ComponentId<T>.Id);
        }
        public unsafe void Remove(int id)
        {
            _vals[id / 64] &= ~(1UL << (id % 64));
        }

        public unsafe bool IsEmpty()
        {
            for (int i = 0; i < 4; i++)
            {
                if (_vals[i] != 0UL) return false;
            }
            return true;
        }

        public unsafe void Clear()
        {
            for (int i = 0; i < 4; i++)
            {
                _vals[i] = 0UL;
            }
        }

        public unsafe bool Intersects(in ComponentSet other)
        {
            for (int i = 0; i < 4; i++)
            {
                if ((_vals[i] & other._vals[i]) != 0UL)
                    return true;
            }
            return false;
        }

        public unsafe bool SupersetOf(in ComponentSet other)
        {
            for (int i = 0; i < 4; i++)
            {
                if ((_vals[i] & other._vals[i]) != other._vals[i])
                    return false;
            }
            return true;
        }

        public override string ToString()
        {
            System.Text.StringBuilder stringbuilder = new System.Text.StringBuilder("[");
            bool isEmpty = true;
            for (int i = 0; i < ComponentId.NumComponents; i++)
            {
                if (Contains(i))
                {
                    stringbuilder.Append(ComponentId.GetType(i).Name);
                    stringbuilder.Append(", ");
                    isEmpty = false;
                }
            }
            if (!isEmpty)
            {
                stringbuilder.Remove(stringbuilder.Length - 2, 2);
            }
            stringbuilder.Append("]");
            return stringbuilder.ToString();
        }

        public unsafe void Serialize(ISerializer serialzier)
        {
            for (int i = 0; i < 4; i++)
            {
                serialzier.Serialize(ref _vals[i]);
            }
        }

        public static ComponentSet Create<T1>() where T1 : unmanaged, IComponent
        {
            ComponentSet set = new ComponentSet();
            set.Add(ComponentId<T1>.Id);
            return set;
        }

        public static ComponentSet Create<T1, T2>() where T1 : unmanaged, IComponent where T2 : unmanaged, IComponent
        {
            ComponentSet set = new ComponentSet();
            set.Add(ComponentId<T1>.Id);
            set.Add(ComponentId<T2>.Id);
            return set;
        }

        public static ComponentSet Create<T1, T2, T3>() where T1 : unmanaged, IComponent where T2 : unmanaged, IComponent where T3 : unmanaged, IComponent
        {
            ComponentSet set = new ComponentSet();
            set.Add(ComponentId<T1>.Id);
            set.Add(ComponentId<T2>.Id);
            set.Add(ComponentId<T3>.Id);
            return set;
        }
    }
}
