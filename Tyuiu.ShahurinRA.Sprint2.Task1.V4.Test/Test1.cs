using Tyuiu.ShahurinRA.Sprint2.Task1.V4.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task1.V4.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void LogicOperations_ReturnExpectedSequence()
    {
        var result = new DataService().GetLogicOperations(175, 176, 414, 414);
        CollectionAssert.AreEqual(new[] { false, false, false, false, true, false }, result);
    }
}
