using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace GbfLib001.Tests
{
    public class CalculatorTests
    {
        //[Fact]：表示一个无参数的测试方法。
        [Fact]
        public void Add_TwoNumbers_ReturnsSum()
        {
            // Arrange
            var calculator = new Calculator();
            int a = 2, b = 3;
            int expected = 5;

            // Act
            int result = calculator.Add(a, b);

            // Assert
            //Assert：用于断言结果是否符合预期。
            Assert.Equal(expected, result);

            // 常用断言方法（xUnit）
            //Assert.Equal(expected, actual)  判断相等
            //Assert.NotEqual(...)    判断不等
            //Assert.True(condition)  判断条件为 true
            //Assert.Throws<TException>(action)   验证抛出指定异常
            //Assert.NotNull(obj) 非空检查
        }

        [Fact]
        public void Divide_ByZero_ThrowsArgumentException()
        {
            // Arrange
            var calculator = new Calculator();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => calculator.Divide(10, 0));
        }

        //[Theory] + [InlineData(...)]：用于数据驱动测试（多个输入组合）。
        [Theory]
        [InlineData(6, 2, 3)]
        [InlineData(9, 3, 3)]
        [InlineData(0, 5, 0)]
        public void Divide_ValidInputs_ReturnsCorrectResult(int dividend, int divisor, int expected)
        {
            // Arrange
            var calculator = new Calculator();

            // Act
            int result = calculator.Divide(dividend, divisor);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}