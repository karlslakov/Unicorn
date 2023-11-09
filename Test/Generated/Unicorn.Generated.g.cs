using Unicorn;
using System;
using System.Text.Json;

namespace Test
{
    public unsafe partial struct TestComponent : IComponent
    {
        public int Value;
        public void Serialize(ISerializer serializer)
        {
            serializer.Serialize(ref Value);
        }
    }
    public partial class TestComponentBlueprint : IBlueprintSchema
    {
        private TestComponent _testComponent;
    
        public void Parse(JsonElement json, StringRegistry stringRegistry)
        {
            _testComponent.Value = json.GetProperty("value").GetInt32();
        }
        public void ApplyToEntity(Entity entity)
        {
            entity.AddComponent(_testComponent);
        }
    }
    public unsafe partial struct Test2Component : IComponent
    {
        public int Val1;
        public TestEnum Val2;
        public void Serialize(ISerializer serializer)
        {
            serializer.Serialize(ref Val1);
            Val2.Serialize(serializer);
        }
    }
    public partial class Test2ComponentBlueprint : IBlueprintSchema
    {
        private Test2Component _test2Component;
    
        public void Parse(JsonElement json, StringRegistry stringRegistry)
        {
            _test2Component.Val1 = json.GetProperty("val1").GetInt32();
            _test2Component.Val2 = Enum.Parse<TestEnum>(json.GetProperty("val2").GetString());
        }
        public void ApplyToEntity(Entity entity)
        {
            entity.AddComponent(_test2Component);
        }
    }
    public unsafe partial struct Test3Component : IComponent
    {
        public int Val1;
        public int Val2;
        public Fix64 Val3;
        public void Serialize(ISerializer serializer)
        {
            serializer.Serialize(ref Val1);
            serializer.Serialize(ref Val2);
            serializer.Serialize(ref Val3);
        }
    }
    public partial class Test3ComponentBlueprint : IBlueprintSchema
    {
        private Test3Component _test3Component;
    
        public void Parse(JsonElement json, StringRegistry stringRegistry)
        {
            _test3Component.Val1 = json.GetProperty("val1").GetInt32();
            _test3Component.Val2 = json.GetProperty("val2").GetInt32();
            _test3Component.Val3 = (Fix64)json.GetProperty("val3").GetDecimal();
        }
        public void ApplyToEntity(Entity entity)
        {
            entity.AddComponent(_test3Component);
        }
    }
    public enum TestEnum
    {
        Stinky,
        Guy,
        Frog,
    }
    public static class TestEnumSerializerExtensions
    {
        public static void Serialize(ref this TestEnum val, ISerializer serializer)
        {
            int x = (int)val;
            serializer.Serialize(ref x);
            val = (TestEnum)x;
        }
    }
    public static class UnicornInitializer
    {
        public static void Init()
        {
            int index = ComponentId.NumComponents;
            ComponentId<TestComponent>.Initialize(index++);
            ComponentId<Test2Component>.Initialize(index++);
            ComponentId<Test3Component>.Initialize(index++);
            RegisterFactories();
        }

        private static void RegisterFactories()
        {
            BlueprintSchemaFactories.AddFactory("test", () => new TestComponentBlueprint());
            BlueprintSchemaFactories.AddFactory("test2", () => new Test2ComponentBlueprint());
            BlueprintSchemaFactories.AddFactory("test3", () => new Test3ComponentBlueprint());
        }
    }
}
