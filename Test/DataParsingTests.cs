using Microsoft.VisualStudio.TestTools.UnitTesting;
using Unicorn;

namespace Test
{
    [TestClass]
    public class DataParsingTests
    {
        [AssemblyInitialize]
        public static void Initialize(TestContext testContext)
        {
            UnicornInitializer.Init();
            Unicorn.UnicornInitializer.Init();
        }

        [TestMethod]
        public unsafe void TestSimple()
        {
            using (EntityRegistry entityRegistry = new EntityRegistry(100))
            {
                StringRegistry stringRegistry = new StringRegistry();
                AssetDatabase assetDatabase = new AssetDatabase();
                DataParser.LoadAll("../../../data/", assetDatabase, stringRegistry);

                StringID testId = stringRegistry.GetId("testBlueprint1");
                EntityBlueprint blueprint = assetDatabase.GetAsset<EntityBlueprint>(testId);

                Entity entity = blueprint.CreateEntity(entityRegistry);

                Test4Component component = entity.Get<Test4Component>();

                Assert.AreEqual(4, component.MyStruct.Potato);
                Assert.AreEqual(12, component.MyStruct.OtherStruct.MyValue);
                Assert.AreEqual(TestEnum.Stinky, component.MyStruct.OtherStruct.MyOtherValue);
            }
        }
    }
}