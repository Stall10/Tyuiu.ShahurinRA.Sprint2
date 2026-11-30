using Tyuiu.ShahurinRA.Sprint2.Task7.V13.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task7.V13.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void PointInsideUpperPart_ReturnsTrue()
        {
            var service = new DataService();
            Assert.IsTrue(service.CheckDotInShadedArea(1.2, 0.6));
        }

        [TestMethod]
        public void PointInsideLowerPart_ReturnsTrue()
        {
            var service = new DataService();
            Assert.IsTrue(service.CheckDotInShadedArea(0.7, -0.5));
        }

        [TestMethod]
        public void PointOutsideRegion_ReturnsFalse()
        {
            var service = new DataService();
            Assert.IsFalse(service.CheckDotInShadedArea(0.5, 0.5));
        }

        [TestMethod]
        public void PointOnBoundary_ReturnsTrue()
        {
            var service = new DataService();
            Assert.IsTrue(service.CheckDotInShadedArea(1, 0));
        }

        [TestMethod]
        public void PointAboveTopBoundary_ReturnsFalse()
        {
            var service = new DataService();
            Assert.IsFalse(service.CheckDotInShadedArea(1, 1.1));
        }
    }
}
