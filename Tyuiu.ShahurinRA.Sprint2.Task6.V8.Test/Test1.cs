using Tyuiu.ShahurinRA.Sprint2.Task6.V8.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task6.V8.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void FindPreviousDay_WithinMonth()
    {
        Assert.AreEqual("14.3", new DataService().FindDateOfPreviousDay(15, 3));
    }

    [TestMethod]
    public void FindPreviousDay_AfterFirstOfMonth()
    {
        Assert.AreEqual("28.2", new DataService().FindDateOfPreviousDay(1, 3));
    }
}
