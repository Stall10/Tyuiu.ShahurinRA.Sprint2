using Tyuiu.ShahurinRA.Sprint2.Task2.V27.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task2.V27.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void CheckShadedGridCells()
    {
        var service = new DataService();
        Assert.IsTrue(service.CheckDotInShadedArea(3, 3));
        Assert.IsTrue(service.CheckDotInShadedArea(9, 4));
        Assert.IsTrue(service.CheckDotInShadedArea(14, 8));
        Assert.IsTrue(service.CheckDotInShadedArea(10, 13));
        Assert.IsFalse(service.CheckDotInShadedArea(1, 1));
        Assert.IsFalse(service.CheckDotInShadedArea(8, 14));
    }
}
