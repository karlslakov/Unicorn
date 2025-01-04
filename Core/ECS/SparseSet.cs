using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Unicorn
{
    public interface ISparseSet : IDisposable, ISerializable
    {
        int Size { get; }
        bool Has(ushort index);
        void Remove(ushort index);
        void Add(ushort index);
        void SerializeMemeber(ushort index, ISerializer serializer);
     
        internal unsafe void _getDensePtr(ushort index, out ushort sparseIndex, out void* data);
        internal void _getSparseIndex(ushort index, out ushort sparseIndex);
    }
    public unsafe class SparseSet<T> : ISparseSet where T : unmanaged, ISerializable
    {
        private const ushort PAGE_BITS = 8;
        private const ushort PAGE_SIZE = 1 << PAGE_BITS;
        private const ushort PAGE_MASK = 0x00FF;        

        public struct Entry
        {
            public ushort SparseIndex;
            public T Item;

            public Entry(ushort index, T item)
            {
                SparseIndex = index;
                Item = item;
            }
        }

        private Dictionary<ushort, IntPtr> _pages;
        private Entry* _dense;
        private ushort _size;
        private int _maxSize;

        public int Size
        {
            get { return _size; }
        }

        public SparseSet(int poolSize)
        {
            _pages = new Dictionary<ushort, IntPtr>();
            _dense = (Entry*)Marshal.AllocHGlobal(sizeof(Entry) * poolSize);
            _size = 0;
            _maxSize = poolSize;
        }

        unsafe void ISparseSet._getDensePtr(ushort index, out ushort sparseIndex, out void* data)
        {
            sparseIndex = _dense[index].SparseIndex;
            data = &_dense[index].Item;
        }

        unsafe void ISparseSet._getSparseIndex(ushort index, out ushort sparseIndex)
        {
            sparseIndex = _dense[index].SparseIndex;
        }

        private void GetPageIdAndOffset(ushort index, out ushort pageId, out ushort offset)
        {
            pageId = (ushort)(index >> PAGE_BITS);
            offset = (ushort)(index & PAGE_MASK);
        }

        private unsafe ushort* GetPage(ushort pageId)
        {
            if (_pages.TryGetValue(pageId, out var result))
            {
                return (ushort*)result;
            }
            result = Marshal.AllocHGlobal(sizeof(ushort) * PAGE_SIZE);
            _pages[pageId] = result;
            return (ushort*)result;
        }

        private unsafe ushort GetDenseIndex(ushort index)
        {
            GetPageIdAndOffset(index, out var pageId, out var offset);
            ushort* page = GetPage(pageId);
            return *(page + offset);
        }

        public bool Has(ushort index)
        {
            ushort denseIndex = GetDenseIndex(index);
            return denseIndex < Size && _dense[denseIndex].SparseIndex == index;
        }

        public T Get(ushort index)
        {
            Debug.Assert(Has(index));

            ushort denseIndex = GetDenseIndex(index);
            return _dense[denseIndex].Item;
        }

        public unsafe T* GetPtr(ushort index)
        {
            Debug.Assert(Has(index));

            ushort denseIndex = GetDenseIndex(index);
            return &_dense[denseIndex].Item;
        }

        public void SerializeMemeber(ushort index, ISerializer serializer)
        {
            Debug.Assert(Has(index));

            ushort denseIndex = GetDenseIndex(index);
            _dense[denseIndex].Item.Serialize(serializer);
        }

        public bool TryGet(ushort index, out T item)
        {
            GetPageIdAndOffset(index, out var pageId, out var offset);
            
            if (!_pages.ContainsKey(pageId))
            {
                item = default;
                return false;
            }

            ushort* page = GetPage(pageId);
            if (page[offset] < Size && _dense[page[offset]].SparseIndex == index)
            {
                item = _dense[page[offset]].Item;
                return true;
            }

            item = default;
            return false;
        }

        public void Remove(ushort index)
        {
            ushort denseIndex = GetDenseIndex(index);
            if (denseIndex >= Size || _dense[denseIndex].SparseIndex != index)
            {
                return;
            }

            if (denseIndex != Size - 1)
            {
                _dense[denseIndex] = _dense[Size - 1];

                Entry swappedEntry = _dense[denseIndex];

                GetPageIdAndOffset(swappedEntry.SparseIndex, out var pageId, out var offset);
                ushort* page = GetPage(pageId);
                page[offset] = denseIndex;
            }
            _size--;
        }

        public void Add(ushort index)
        {
            Add(index, default);
        }

        public void Add(ushort index, T item)
        {
            GetPageIdAndOffset(index, out var pageId, out var offset);
            ushort* page = GetPage(pageId);

            if (page[offset] < Size && _dense[page[offset]].SparseIndex == index)
                return;

            if (_size >= _maxSize)
            {
                Debug.Fail($"{typeof(T).Name} overflow pool size of {_maxSize}");
                return;
            }

            _dense[_size] = new Entry(index, item);
            page[offset] = _size;
            _size++;
        }

        public void Dispose()
        {
            Marshal.FreeHGlobal((IntPtr)_dense);
            foreach (ushort* page in _pages.Values)
            {
                Marshal.FreeHGlobal((IntPtr)page);
            }
            _dense = null;
            _pages.Clear();
            _pages = null;
            _size = 0;
        }

        public void Serialize(ISerializer serializer)
        {
            serializer.Serialize(ref _size);
            for (ushort denseIndex = 0; denseIndex < _size; denseIndex++)
            {
                serializer.Serialize(ref _dense[denseIndex].SparseIndex);
                _dense[denseIndex].Item.Serialize(serializer);
                if (serializer.SerializationMode == SerializationMode.Read)
                {
                    GetPageIdAndOffset(_dense[denseIndex].SparseIndex, out var pageId, out var offset);
                    ushort* page = GetPage(pageId);
                    page[offset] = denseIndex;
                }
            }
        }
    }
}
