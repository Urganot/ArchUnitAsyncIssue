namespace ArchUnitAsyncIssue.Tests;

public class UnitTest1
{
    [Fact]
    public void NonAsyncTest()
    {
        var timeStamp = DateTime.Now;
    }
    
    [Fact]
    public async Task AsyncTest()
    {
        //var timeStamp = DateTime.Now;
        await Task.Run(TestMethod);

        void TestMethod()
        {
            var asd = DateTime.Now;
        }
    }

}