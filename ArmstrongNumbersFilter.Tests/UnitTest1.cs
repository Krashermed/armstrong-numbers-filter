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


    [TestCase(new[] { -153, -1, 0, 7, 10, 123, 153, 370, 371, 407, 1000, 1634, 8208, 9474, int.MaxValue })]
    public void TestValues(IList<int> input)
    {
        IList<int> actual = ArmstrongFilter.GetArmstrongNumbers(input);
        int[] expected = [0, 7, 153, 370, 371, 407, 1634, 8208, 9474];

        Assert.That(actual, Is.EquivalentTo(expected));
    }//s
}
