using SkiResults;

namespace SkiResults.Tests
{
    public class TimeUtilsTests
    {
        [Fact]
        public void T01_ParseTimeTest_OnlySeconds()
        {
            string timeString = "40.70";
            double actual = TimeUtils.ParseTime(timeString);
            double expected = 40.7;
            Assert.Equal(expected, actual, 5);
        }

        [Fact]
        public void T02_ParseTimeTest_MinutesAndSeconds()
        {
            string timeString = "1:40.70";
            double actual = TimeUtils.ParseTime(timeString);
            double expected = 100.7;
            Assert.Equal(expected, actual, 5);
        }
    }
}
