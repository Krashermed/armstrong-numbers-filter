namespace ArmstrongNumbersFilter.Tests;

[TestFixture]
public class Tests
{
    [Test]
    public void GetArmstrongNumbersNull() 
    {
        Assert.Throws<ArgumentNullException>(() => ArmstrongFilter.GetArmstrongNumbers(null!)); 
    }
    [Test]
    public void GetArmstrongNumbersEmpty() 
    {
        Assert.That(ArmstrongFilter.GetArmstrongNumbers([]), Is.Empty);
    }


    [TestCase(new[] { -153, -1, 0, 7, 10, 123, 153, 370, 371, 407, 1000, 1634, 8208, 9474, int.MaxValue }, ExpectedResult= true)]
    public bool TestValues(IList<int> input)
    {
        var reter = ArmstrongFilter.GetArmstrongNumbers(input);
        var expected = new[] { 0, 7, 153, 370, 371, 407, 1634, 8208, 9474 };
        return reter == expected;
    }
}
