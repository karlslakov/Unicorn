using System.Reflection;

namespace Unicorn
{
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

        void Serialize(ref ushort value);
        void Serialize(ref int value);
        void Serialize(ref uint value);
        void Serialize(ref long value);
        void Serialize(ref ulong value);
        void Serialize(ref bool value);
        void Serialize(ref string value);
        void Serialize(ref byte value);
        void Serialize(ref Fix64 value);
    }
    public class WriteSerializer : ISerializer
    {
        public SerializationMode SerializationMode { get { return SerializationMode.Write; } }
        private BinaryWriter _writer;
        public WriteSerializer(BinaryWriter writer)
        {
            _writer = writer;
        }

        public void Serialize(ref ushort value)
        {
            _writer.Write(value);
        }

        public void Serialize(ref int value)
        {
            _writer.Write(value);
        }

        public void Serialize(ref uint value)
        {
            _writer.Write(value);
        }

        public void Serialize(ref long value)
        {
            _writer.Write(value);
        }

        public void Serialize(ref ulong value)
        {
            _writer.Write(value);
        }

        public void Serialize(ref bool value)
        {
            _writer.Write(value);
        }

        public void Serialize(ref string value)
        {
            _writer.Write(value);
        }

        public void Serialize(ref byte value)
        {
            _writer.Write(value);
        }

        public void Serialize(ref Fix64 value)
        {
            value.Serialize(this);
        }
    }
    public class ReadSerializer : ISerializer
    {
        public SerializationMode SerializationMode { get { return SerializationMode.Read; } }
        private BinaryReader _reader;

        public ReadSerializer(BinaryReader reader)
        {
            _reader = reader;
        }

        public void Serialize(ref ushort value)
        {
            value = _reader.ReadUInt16();
        }

        public void Serialize(ref int value)
        {
            value = _reader.ReadInt32();
        }

        public void Serialize(ref uint value)
        {
            value = _reader.ReadUInt32();
        }

        public void Serialize(ref long value)
        {
            value = _reader.ReadInt64();
        }

        public void Serialize(ref ulong value)
        {
            value = _reader.ReadUInt64();
        }

        public void Serialize(ref bool value)
        {
            value = _reader.ReadBoolean();
        }

        public void Serialize(ref string value)
        {
            value = _reader.ReadString();
        }

        public void Serialize(ref byte value)
        {
            value = _reader.ReadByte();
        }
        public void Serialize(ref Fix64 value)
        {
            value.Serialize(this);
        }
    }
}
