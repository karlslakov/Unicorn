using Unicorn;
using System;
using System.Text.Json;

namespace Unicorn
{
    public partial struct TagID : IEquatable<TagID>, ISerializable
    {
        public static readonly TagID None = default;
        public uint Id;
        public TagID(uint id)
        {
            Id = id;
        }
        public TagID Next()
        {
            return new TagID(Id + 1);
        }
        public bool HasValue()
        {
            return Id != 0;
        }
        public bool Equals(TagID other)
        {
            return Id == other.Id;
        }

        public override bool Equals(object obj)
        {
            if (obj is not TagID other) return false;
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

        public static bool operator ==(TagID left, TagID right)
        {
            return left.Id == right.Id;
        }

        public static bool operator !=(TagID left, TagID right)
        {
            return left.Id != right.Id;
        }
    }
    public partial struct TagSetID : IEquatable<TagSetID>, ISerializable
    {
        public static readonly TagSetID None = default;
        public uint Id;
        public TagSetID(uint id)
        {
            Id = id;
        }
        public TagSetID Next()
        {
            return new TagSetID(Id + 1);
        }
        public bool HasValue()
        {
            return Id != 0;
        }
        public bool Equals(TagSetID other)
        {
            return Id == other.Id;
        }

        public override bool Equals(object obj)
        {
            if (obj is not TagSetID other) return false;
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

        public static bool operator ==(TagSetID left, TagSetID right)
        {
            return left.Id == right.Id;
        }

        public static bool operator !=(TagSetID left, TagSetID right)
        {
            return left.Id != right.Id;
        }
    }
    public partial struct AssetID : IEquatable<AssetID>, ISerializable
    {
        public static readonly AssetID None = default;
        public uint Id;
        public AssetID(uint id)
        {
            Id = id;
        }
        public AssetID Next()
        {
            return new AssetID(Id + 1);
        }
        public bool HasValue()
        {
            return Id != 0;
        }
        public bool Equals(AssetID other)
        {
            return Id == other.Id;
        }

        public override bool Equals(object obj)
        {
            if (obj is not AssetID other) return false;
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

        public static bool operator ==(AssetID left, AssetID right)
        {
            return left.Id == right.Id;
        }

        public static bool operator !=(AssetID left, AssetID right)
        {
            return left.Id != right.Id;
        }
    }
    public class EntityBlueprintAssetBase : IAsset
    {
        public AssetID AssetID { get; set; }
        public bool IsSingleton { get { return false; } }
        public virtual void Parse(JsonElement json, ILoadtimeDependencyHolder deps)
        {
        }
    }
    public unsafe partial class EntityBlueprint : EntityBlueprintAssetBase
    {
    }
    public unsafe partial struct BlueprintComponent : IComponent
    {
        public AssetID BlueprintID;
        public void Serialize(ISerializer serializer)
        {
            BlueprintID.Serialize(serializer);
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
