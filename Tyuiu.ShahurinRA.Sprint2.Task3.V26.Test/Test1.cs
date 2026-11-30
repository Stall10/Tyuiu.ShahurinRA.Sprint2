using Tyuiu.ShahurinRA.Sprint2.Task3.V26.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task3.V26.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void CalculateAtZero_UsesSecondBranch()
    {
        Assert.AreEqual(1.667, new DataService().Calculate(0));
    }

    [TestMethod]
    public void CalculateBelowMinusThirty_UsesLastBranch()
    {
        Assert.AreEqual(-247.968, new DataService().Calculate(-31));
    }
}
