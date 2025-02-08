using System.Runtime.CompilerServices;
using System.Text;

namespace Unicorn
{
    // copying LiteNetLib impl

    public static class SerializationUtils
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void GetBytes<T>(byte[] bytes, int startIndex, T value) where T : unmanaged
        {
            if (bytes.Length < startIndex + Unsafe.SizeOf<T>())
                throw new IndexOutOfRangeException();
            Unsafe.As<byte, T>(ref bytes[startIndex]) = value;
        }
    }
    public enum SerializationMode
    {
        Read,
        Write
    }
    public interface ISerializable
    {
        void Serialize(ISerializer serializer);
    }
    public interface ISerializer
    {
        SerializationMode SerializationMode { get; }
        int Position { get; }

        void Serialize(ref ushort value);
        void Serialize(ref int value);
        void Serialize(ref uint value);
        void Serialize(ref long value);
        void Serialize(ref ulong value);
        void Serialize(ref bool value);
        void Serialize(ref string value);
        void Serialize(ref string value, int maxLength);
        void Serialize(ref byte value);
        void Serialize(ref Fix64 value);

    }
    public class WriteSerializer : ISerializer
    {
        public SerializationMode SerializationMode { get { return SerializationMode.Write; } }

        public static readonly ThreadLocal<UTF8Encoding> uTF8Encoding = new ThreadLocal<UTF8Encoding>(() => new UTF8Encoding(false, true));


        private byte[] _data;
        private int _position;
        private bool _autoResize;

        public int Position => _position;

        public WriteSerializer()
        {

        }

        public void WriteTo(byte[] buffer)
        {
            _data = buffer;
            _position = 0;
            _autoResize = false;
        }

        public void Initialize(int size, bool autoResize)
        {
            _data = new byte[size];
            _position = 0;
            _autoResize = autoResize;
        }

        public void Reset()
        {
            _position = 0;
        }

        public byte[] GetData()
        {
            return _data;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ResizeIfNeed(int newSize)
        {
            if (_data.Length < newSize)
            {
                Array.Resize(ref _data, Math.Max(newSize, _data.Length * 2));
            }
        }

        public void Serialize(ref ushort value)
        {
            if (_autoResize)
                ResizeIfNeed(_position + 2);
            SerializationUtils.GetBytes(_data, _position, value);
            _position += 2;
        }

        public void Serialize(ref int value)
        {
            if (_autoResize)
                ResizeIfNeed(_position + 4);
            SerializationUtils.GetBytes(_data, _position, value);
            _position += 4;
        }

        public void Serialize(ref uint value)
        {
            if (_autoResize)
                ResizeIfNeed(_position + 4);
            SerializationUtils.GetBytes(_data, _position, value);
            _position += 4;
        }

        public void Serialize(ref long value)
        {
            if (_autoResize)
                ResizeIfNeed(_position + 8);
            SerializationUtils.GetBytes(_data, _position, value);
            _position += 8;
        }

        public void Serialize(ref ulong value)
        {
            if (_autoResize)
                ResizeIfNeed(_position + 8);
            SerializationUtils.GetBytes(_data, _position, value);
            _position += 8;
        }

        public void Serialize(ref bool value)
        {
            byte val = (byte)(value ? 1 : 0);
            Serialize(ref val);
        }
        public void Serialize(ref string value)
        {
            Serialize(ref value, 0);
        }

        /// <summary>
        /// Note that "maxLength" only limits the number of characters in a string, not its size in bytes.
        /// </summary>
        public void Serialize(ref string value, int maxLength)
        {
            ushort usize = 0;
            if (string.IsNullOrEmpty(value))
            {
                Serialize(ref usize);
                return;
            }

            int length = maxLength > 0 && value.Length > maxLength ? maxLength : value.Length;
            int maxSize = uTF8Encoding.Value.GetMaxByteCount(length);
            if (_autoResize)
                ResizeIfNeed(_position + maxSize + sizeof(ushort));
            int size = uTF8Encoding.Value.GetBytes(value, 0, length, _data, _position + sizeof(ushort));
            if (size == 0)
            {
                Serialize(ref usize);
                return;
            }
            usize = checked((ushort)(size + 1));
            Serialize(ref usize);
            _position += size;
        }

        public void Serialize(ref byte value)
        {
            if (_autoResize)
                ResizeIfNeed(_position + 1);
            _data[_position] = value;
            _position++;
        }

        public void Serialize(ref Fix64 value)
        {
            value.Serialize(this);
        }
    }
    public class ReadSerializer : ISerializer
    {
        public SerializationMode SerializationMode { get { return SerializationMode.Read; } }
        protected byte[] _data;
        protected int _position;

        public int Position => _position;

        public ReadSerializer()
        {

        }

        public void Read(byte[] buffer)
        {
            _data = buffer;
            _position = 0;
        }

        public void Copy(byte[] buffer)
        {
            if (_data == null)
                _data = new byte[buffer.Length];
            else if (_data.Length < buffer.Length)
                Array.Resize(ref _data, buffer.Length);
            Buffer.BlockCopy(buffer, 0, _data, 0, buffer.Length);
        }

        public void Serialize(ref ushort value)
        {
            value = BitConverter.ToUInt16(_data, _position);
            _position += 2;
        }

        public void Serialize(ref int value)
        {
            value = BitConverter.ToInt32(_data, _position);
            _position += 4;
        }

        public void Serialize(ref uint value)
        {
            value = BitConverter.ToUInt32(_data, _position);
            _position += 4;
        }

        public void Serialize(ref long value)
        {
            value = BitConverter.ToInt64(_data, _position);
            _position += 8;
        }

        public void Serialize(ref ulong value)
        {
            value = BitConverter.ToUInt64(_data, _position);
            _position += 8;
        }

        public void Serialize(ref bool value)
        {
            byte val = 0;
            Serialize(ref val);
            value = val == 1;
        }

        public void Serialize(ref string value, int maxLength)
        {
            ushort size = 0;
            Serialize(ref size);
            if (size == 0)
            {
                value = string.Empty;
                return;
            }

            int actualSize = size - 1;
            value = maxLength > 0 && WriteSerializer.uTF8Encoding.Value.GetCharCount(_data, _position, actualSize) > maxLength ?
                string.Empty :
                WriteSerializer.uTF8Encoding.Value.GetString(_data, _position, actualSize);
            _position += actualSize;
        }

        public void Serialize(ref string value)
        {
            ushort size = 0;
            Serialize(ref size);
            if (size == 0)
            {
                value = string.Empty;
                return;
            }

            int actualSize = size - 1;
            value = WriteSerializer.uTF8Encoding.Value.GetString(_data, _position, actualSize);
            _position += actualSize;
        }


        public void Serialize(ref byte value)
        {
            value = _data[_position];
            _position++;
        }
        public void Serialize(ref Fix64 value)
        {
            value.Serialize(this);
        }
    }
}
