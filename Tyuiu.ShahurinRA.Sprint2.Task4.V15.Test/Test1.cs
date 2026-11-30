using Tyuiu.ShahurinRA.Sprint2.Task4.V15.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task4.V15.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculate_UsesTernaryFormula()
    {
        var result = new DataService().Calculate(4, 9);
        Assert.AreEqual(83.7, result);
    }
}
