using Microsoft.VisualStudio.TestTools.UnitTesting;
using Unicorn;
using System.Text.Json;

namespace Test
{
    [TestClass]
    public class SparseSetTests
    {
        private struct TestData : ISerializable
        {
            public int Value;
            public TestData(int value)
            {
                Value = value;
            }

            public void Serialize(ISerializer serializer)
            {
                serializer.Serialize(ref Value);
            }
        }

        [TestMethod]
        public void TestSimple()
        {
            SparseSet<TestData> set = new SparseSet<TestData>(10);


            Assert.IsFalse(set.Has(13));

            set.Add(45, new TestData(5));

            Assert.IsTrue(set.Has(45));

            Assert.AreEqual(set.Get(45).Value, 5);

            set.Remove(45);

            Assert.IsFalse(set.Has(45));
        }
    }
}