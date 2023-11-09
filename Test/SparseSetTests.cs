using Microsoft.VisualStudio.TestTools.UnitTesting;
using Unicorn;
using System.Text.Json;

namespace Test
{
    [TestClass]
    public class SparseSetTests
    {
        private struct TestData
        {
            public int Value;
            public TestData(int value)
            {
                Value = value;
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

        [TestMethod] 
        public void TestJsonDeserialization()
        {
            string json = @"{ ""Value"": 7 }";
            TestComponent tc = JsonSerializer.Deserialize<TestComponent>(json, new JsonSerializerOptions { IncludeFields = true });

            JsonDocument b = JsonDocument.Parse(json);
            b.RootElement.TryGetProperty("Value", out var value);
            Assert.AreEqual(7, value.GetInt32());

            Assert.AreEqual(7, tc.Value);
        }
    }
}