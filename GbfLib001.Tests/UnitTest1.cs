namespace GbfLib001.Tests
{
    //创建 xUint 工程，使用 xUnit 模板
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            Class1 class1 = new Class1();
            string msg = class1.SayHello("Li Ming");
            Assert.Equal("Hello, Li Ming!", msg);
        }
    }
}