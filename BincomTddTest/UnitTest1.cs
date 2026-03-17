using BincomTdd;
using System.ComponentModel;

namespace BincomTddTest
{
    public class UnitTest1
    {
        [Fact]
        public void AddNumber()
        {
            var add = new AddNum();
            int expected = add.Add(2, 3);
            int actual = 5;
            Assert.Equal(actual, expected);    
        }
    }
}