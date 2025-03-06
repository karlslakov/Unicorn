using System.Runtime.InteropServices;

namespace Unicorn
{
    [StructLayout(LayoutKind.Explicit)]
    public struct EntityId : ISerializable, IEquatable<EntityId>
    {
        [FieldOffset(0)]
        public ushort Id;
        [FieldOffset(2)]
        public ushort Version;

        public static readonly EntityId None = new EntityId(0, 0);

        public EntityId(ushort id, ushort version)
        {
            Id = id;
            Version = version;
        }

        public void Serialize(ISerializer serializer)
        {
            serializer.Serialize(ref Id);
            serializer.Serialize(ref Version);
        }

        public bool HasValue()
        {
            return Version != 0;
        }

        public static bool operator ==(EntityId left, EntityId right)
        {
            return left.Id == right.Id && left.Version == right.Version;
        }

        public static bool operator !=(EntityId left, EntityId right)
        {
            return left.Id != right.Id || left.Version != right.Version;
        }

        public override bool Equals(object obj)
        {
            if (obj is not EntityId entityId)
            {
                return false;
            }
            return this == entityId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Version); 
        }

        public override string ToString()
        {
            return $"[Entity Id: {Id} Version: {Version}]";
        }

        public bool Equals(EntityId other)
        {
            return this == other;
        }
    }
}
