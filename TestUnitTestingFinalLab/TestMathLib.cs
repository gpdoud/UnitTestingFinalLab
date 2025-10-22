namespace TestUnitTestingFinalLab;

[TestClass]
public sealed class TestMathLib {

    [TestMethod]
    [DataRow(2, 2)]
    [DataRow(6, 3)]
    [DataRow(120, 5)]
    public void TestFact(int result, int x) {
        Assert.AreEqual(result, MathLab.MathLib.Fact(x));
    }

    [TestMethod]
    [DataRow(4, 2, 2)]
    [DataRow(27, 3, 3)]
    [DataRow(1024, 4, 5)]
    public void TestPow(int result, int x, int y) {
        Assert.AreEqual(result, MathLab.MathLib.Pow(x, y));
    }

    [TestMethod]
    [DataRow(1, 5, 2)]
    [DataRow(0, 12, 2)]
    [DataRow(2, 16, 14)]
    public void TestMod(int result, int x, int y) {
        Assert.AreEqual(result, MathLab.MathLib.Mod(x, y));
    }

    [TestMethod]
    [DataRow(true, 4, 2)]
    [DataRow(false, 5, 2)]
    [DataRow(true, 24, 6)]
    [DataRow(false, 25, 3)]
    public void TestDivEven(bool result, int x, int y) {
        Assert.IsTrue(result == MathLab.MathLib.DivEven(x, y));
    }
}
