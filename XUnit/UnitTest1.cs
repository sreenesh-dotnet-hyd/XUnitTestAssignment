using ArithmeticLib;

namespace XUnit
{
    public class UnitTest1
    {
        [Fact]
        public void IsSumReturnsCorrectValue()
        {
            int result = Arithmetic.SumOfTwoNumbers(3, 4);
            Assert.Equal(7, result);
        }
    }
}