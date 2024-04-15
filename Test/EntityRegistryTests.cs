using Microsoft.VisualStudio.TestTools.UnitTesting;
using Unicorn;

namespace Test
{
    [TestClass]
    public class EntityRegistryTests
    {

        [TestMethod]
        public unsafe void TestSimple()
        {
            using (EntityRegistry entityRegistry = new EntityRegistry(100))
            {

                Assert.IsFalse(entityRegistry.Exists(new EntityId()));

                EntityId newEntity = entityRegistry.CreateEntity();

                Assert.IsTrue(entityRegistry.Exists(newEntity));

                TestComponent testComponent = new TestComponent { Value = 7 };

                Assert.IsFalse(entityRegistry.HasComponent<TestComponent>(newEntity));

                entityRegistry.AddComponent<TestComponent>(newEntity, testComponent);

                Assert.IsTrue(entityRegistry.HasComponent<TestComponent>(newEntity));

                Assert.AreEqual(7, entityRegistry.GetComponent<TestComponent>(newEntity).Value);

                TestComponent* ptr = entityRegistry.GetComponentPtr<TestComponent>(newEntity);
                ptr->Value = 2;

                Assert.AreEqual(2, entityRegistry.GetComponent<TestComponent>(newEntity).Value);

                entityRegistry.RemoveComponent<TestComponent>(newEntity);

                Assert.IsFalse(entityRegistry.HasComponent<TestComponent>(newEntity));

                entityRegistry.AddComponent<TestComponent>(newEntity, testComponent);

                Assert.IsTrue(entityRegistry.HasComponent<TestComponent>(newEntity));

                Assert.AreEqual(7, entityRegistry.GetComponent<TestComponent>(newEntity).Value);

                entityRegistry.Destroy(newEntity);

                Assert.IsFalse(entityRegistry.Exists(newEntity));

                EntityId secondEntity = entityRegistry.CreateEntity();

                Assert.IsFalse(entityRegistry.HasComponent<TestComponent>(secondEntity));

                entityRegistry.GetOrAddComponent<TestComponent>(secondEntity);

                for (int i = 0; i < 20; i++)
                {
                    entityRegistry.Destroy(secondEntity);
                    secondEntity = entityRegistry.CreateEntity();
                    Assert.IsFalse(entityRegistry.HasComponent<TestComponent>(secondEntity));

                    entityRegistry.GetOrAddComponent<TestComponent>(secondEntity);
                    Assert.IsTrue(entityRegistry.HasComponent<TestComponent>(secondEntity));
                }

            }
        }

        [TestMethod]
        public unsafe void TestViews()
        {
            using (EntityRegistry registery = new EntityRegistry(100))
            {
                EntityId a = registery.CreateEntity();
                EntityId b = registery.CreateEntity();
                EntityId c = registery.CreateEntity();


                registery.AddComponent<Test2Component>(a);
                registery.AddComponent<TestComponent>(a);

                registery.AddComponent<Test3Component>(b);

                registery.AddComponent<Test3Component>(c);
                registery.AddComponent<TestComponent>(c);

                int count = 0;
                var view = registery.View<TestComponent>();

                while (view.Next(out EntityId entity, out TestComponent* testComponent))
                {
                    count++;
                };

                Assert.AreEqual(2, count);

                count = 0;
                view = registery.View<TestComponent>(exclude: ComponentSet.Create<Test2Component>());

                while (view.Next(out EntityId entity, out TestComponent* testComponent))
                {
                    count++;
                };

                Assert.AreEqual(1, count);

                count = 0;
                var newView = registery.View<Test3Component>(any: ComponentSet.Create<TestComponent>());

                while (newView.Next(out EntityId entity, out Test3Component* testComponent))
                {
                    count++;
                    testComponent->Val1 = 9;
                };

                Assert.AreEqual(1, count);
                Assert.AreEqual(9, registery.GetComponent<Test3Component>(c).Val1);
            }
        }
    }
}