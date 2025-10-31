using ArithmeticLib;

namespace ArithemticXUnitTest
{
    public class UnitTest1
    {
        [Fact]
        public void IsSumReturningCorrectValue()
        {
            int result = Arithmetic.SumOfTwoNumbers(3, 4);
            Assert.Equal(7, result);
        }

        [Fact]
        public void IsDifferenceReturningCorrectValue()
        {
            int result = Arithmetic.DifferenceOfTwoNumbers(3, 4);
            Assert.Equal(-1, result);
        }

        [Fact]
        public void IsProductReturningCorrectValue()
        {
            int result = Arithmetic.ProductOfTwoNumbers(3, 4);
            Assert.Equal(12, result);
        }

        [Fact]
        public void IsDivisionReturningCorrectValue()
        {
            double result = Arithmetic.DivisionOfTwoNumbers(3, 3);
            Assert.Equal(1, result);
        }

    }
}