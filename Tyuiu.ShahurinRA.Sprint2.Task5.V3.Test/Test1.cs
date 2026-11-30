using Tyuiu.ShahurinRA.Sprint2.Task5.V3.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task5.V3.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void FindDayName_ReturnsRussianWeekday()
    {
        Assert.AreEqual("Понедельник", new DataService().FindDayName(1));
        Assert.AreEqual("Воскресенье", new DataService().FindDayName(7));
    }
}
