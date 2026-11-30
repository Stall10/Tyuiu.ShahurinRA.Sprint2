using Tyuiu.ShahurinRA.Sprint2.Task0.V5.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task0.V5.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void CompareOperations_ReturnsExpectedSequence()
    {
        var result = new DataService().GetCompareOperations(105, 223);
        CollectionAssert.AreEqual(new[] { false, true, true, true, false, true }, result);
    }
}
