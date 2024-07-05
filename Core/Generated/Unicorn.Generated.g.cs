using Unicorn;
using System;
using System.Text.Json;

namespace Unicorn
{
    public partial struct StringID : IEquatable<StringID>, ISerializable
    {
        public static readonly StringID None = default;
        public uint Id;
        public StringID(uint id)
        {
            Id = id;
        }
        public StringID Next()
        {
            return new StringID(Id + 1);
        }
        public bool HasValue()
        {
            return Id != 0;
        }
        public bool Equals(StringID other)
        {
            return Id == other.Id;
        }

        public override bool Equals(object obj)
        {
            if (obj is not StringID other) return false;
            return Equals(other);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public void Serialize(ISerializer serializer)
        {
            serializer.Serialize(ref Id);
        }

        public static bool operator ==(StringID left, StringID right)
        {
            return left.Id == right.Id;
        }

        public static bool operator !=(StringID left, StringID right)
        {
            return left.Id != right.Id;
        }
    }
    public partial struct StringSetID : IEquatable<StringSetID>, ISerializable
    {
        public static readonly StringSetID None = default;
        public uint Id;
        public StringSetID(uint id)
        {
            Id = id;
        }
        public StringSetID Next()
        {
            return new StringSetID(Id + 1);
        }
        public bool HasValue()
        {
            return Id != 0;
        }
        public bool Equals(StringSetID other)
        {
            return Id == other.Id;
        }

        public override bool Equals(object obj)
        {
            if (obj is not StringSetID other) return false;
            return Equals(other);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public void Serialize(ISerializer serializer)
        {
            serializer.Serialize(ref Id);
        }

        public static bool operator ==(StringSetID left, StringSetID right)
        {
            return left.Id == right.Id;
        }

        public static bool operator !=(StringSetID left, StringSetID right)
        {
            return left.Id != right.Id;
        }
    }
    public class EntityBlueprintAssetBase : IAsset
    {
        public StringID AssetNameID { get; set; }
        public bool IsSingleton { get { return false; } }
        public virtual void Parse(JsonElement json, StringRegistry stringRegistry)
        {
        }
    }
    public unsafe partial class EntityBlueprint : EntityBlueprintAssetBase
    {
    }
    public unsafe partial struct BlueprintComponent : IComponent
    {
        public StringID BlueprintName;
        public void Serialize(ISerializer serializer)
        {
            BlueprintName.Serialize(serializer);
        }
    }
    public static class UnicornInitializer
    {
        public static void Init()
        {
            int index = ComponentId.NumComponents;
            ComponentId<BlueprintComponent>.Initialize(index++);
            RegisterFactories();
        }

        private static void RegisterFactories()
        {
            AssetFactories.AddFactory("entity_blueprint", () => new EntityBlueprint());
        }
    }
}
