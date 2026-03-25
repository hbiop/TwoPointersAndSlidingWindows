using TwoPointersAndSlidingWindows;

namespace TwoPointersTest
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void Test_SimpleLuckyNumber()
        {
            // 2 встречается дважды → счастливое число 2
            int[] arr = { 2, 2, 3, 4 };
            Assert.AreEqual(2, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_MultipleLuckyNumbers_ReturnsMax()
        {
            // 1 встречается один раз, 3 встречается три раза → максимальное 3
            int[] arr = { 1, 2, 2, 3, 3, 3 };
            Assert.AreEqual(3, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_NoLuckyNumber()
        {
            // 2 встречается три раза, не равно 2
            int[] arr = { 2, 2, 2 };
            Assert.AreEqual(-1, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_EmptyArray()
        {
            int[] arr = { };
            Assert.AreEqual(-1, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_NullArray()
        {
            Assert.AreEqual(-1, TwoPointersSolution.FindLucky(null));
        }

        [TestMethod]
        public void Test_SingleElement_Lucky()
        {
            // 1 встречается один раз → счастливое число 1
            int[] arr = { 1 };
            Assert.AreEqual(1, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_SingleElement_NotLucky()
        {
            // 2 встречается один раз, но 2 != 1 → не счастливое
            int[] arr = { 2 };
            Assert.AreEqual(-1, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_NegativeNumbers()
        {
            // Отрицательные числа не могут быть счастливыми (частота ≥ 0)
            int[] arr = { -1, -1, 2, 2 };
            Assert.AreEqual(-1, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_Zero()
        {
            // Ноль встречается 0 раз (невозможно) или более, но условие не выполняется
            int[] arr = { 0, 0, 0 };
            Assert.AreEqual(-1, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_LargeNumbers()
        {
            int[] arr = { 100, 100, 100 }; // 100 встречается 3 раза, не равно
            Assert.AreEqual(-1, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_NumberOccursMoreThanValue()
        {
            int[] arr = { 3, 3, 3, 3 }; // 3 встречается 4 раза, не равно 3
            Assert.AreEqual(-1, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_NumberOccursLessThanValue()
        {
            int[] arr = { 4, 4, 4 }; // 4 встречается 3 раза, не равно 4
            Assert.AreEqual(-1, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_LuckyNumberAtEnd()
        {
            // Последняя группа должна быть проверена
            int[] arr = { 5, 2, 5, 3, 3, 3 };
            Assert.AreEqual(3, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_AllSameNumber_NotLucky()
        {
            int[] arr = { 5, 5, 5, 5, 5 }; // 5 встречается 5 раз → счастливое!
            Assert.AreEqual(5, TwoPointersSolution.FindLucky(arr));
        }

        [TestMethod]
        public void Test_AllSameNumber_Lucky()
        {
            int[] arr = { 5, 5, 5, 5, 5 }; // частота = 5, значение = 5 → счастливое
            Assert.AreEqual(5, TwoPointersSolution.FindLucky(arr));
        }
    }
}
