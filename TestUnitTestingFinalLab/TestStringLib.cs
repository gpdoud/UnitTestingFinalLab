namespace TestUnitTestingFinalLab;

[TestClass]
public class TestStringLib {

    [TestMethod]
    [DataRow("HELLO", "hello")]
    [DataRow("THANK YOU", "ThAnK yOu")]
    [DataRow("ALL UPPER 123", "ALL UPPER 123")]
    public void TestToUpper(string result, string str) {
        Assert.AreEqual(result, UnitTestingFinalLab.StringLib.ToUpper(str));
    }

    [TestMethod]
    [DataRow("hello", "HELLO")]
    [DataRow("thank you", "ThAnK yOu")]
    [DataRow("all lower 123", "all lower 123")]
    public void TestToLower(string result, string str) {
        Assert.AreEqual(result, UnitTestingFinalLab.StringLib.ToLower(str));
    }

    [TestMethod]
    [DataRow("olleh", "hello")]
    [DataRow("uoy knaht", "thank you")]
    [DataRow("321 rewol lla", "all lower 123")]
    public void TestReverse(string result, string str) {
        Assert.AreEqual(result, UnitTestingFinalLab.StringLib.Reverse(str));
    }

    [TestMethod]
    [DataRow(5, "hello")]
    [DataRow(9, "thank you")]
    [DataRow(13, "all lower 123")]
    public void TestCount(int result, string str) {
        Assert.AreEqual(result, UnitTestingFinalLab.StringLib.Count(str));
    }

    [TestMethod]
    [DataRow("hello", "  hello  ")]
    [DataRow("thank you", "             thank you     ")]
    [DataRow("all lower 123", " all lower 123 ")]
    public void TestTrim(string result, string str) {
        Assert.AreEqual(result, UnitTestingFinalLab.StringLib.Trim(str));
    }

    [TestMethod]
    [DataRow("hello   ", "  hello   ")]
    [DataRow("thank you      ", "        thank you      ")]
    [DataRow("all lower 123  ", " all lower 123  ")]
    public void TestLeftTrim(string result, string str) {
        Assert.AreEqual(result, UnitTestingFinalLab.StringLib.TrimLeft(str));
    }

    [TestMethod]
    [DataRow("   hello", "   hello   ")]
    [DataRow("      thank you", "      thank you      ")]
    [DataRow("   all lower 123", "   all lower 123        ")]
    public void TestRightTrim(string result, string str) {
        Assert.AreEqual(result, UnitTestingFinalLab.StringLib.TrimRight(str));
    }
}
