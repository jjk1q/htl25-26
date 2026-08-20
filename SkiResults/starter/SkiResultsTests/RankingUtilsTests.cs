using SkiResults;

namespace SkiResults.Tests
{
    public class RankingUtilsTests
    {
        [Fact]
        public void T01_CalculateTotalTimes_SetsTotalTime_WhenBothRunsCompleted()
        {
            SkiResult[] results = new SkiResult[]
            {
                new SkiResult("Mario MATT", "AUT", 40.0) { TimeRun2 = 42.0 }
            };

            RankingUtils.CalculateTotalTimes(results);

            Assert.Equal(82.0, results[0].TotalTime, 5);
            Assert.NotEqual(RankingUtils.DISQUALIFIED, results[0].Rank);
        }

        [Fact]
        public void T02_CalculateTotalTimes_DisqualifiesRunner_WhenSecondRunMissing()
        {
            SkiResult[] results = new SkiResult[]
            {
                new SkiResult("Andre MYHRER", "SWE", 40.0)
            };

            RankingUtils.CalculateTotalTimes(results);

            Assert.Equal(0.0, results[0].TimeRun2, 5);
            Assert.Equal(0.0, results[0].TotalTime, 5);
            Assert.Equal(RankingUtils.DISQUALIFIED, results[0].Rank);
        }

        [Fact]
        public void T03_SortByTotalTime_OrdersAscending_AndPlacesDisqualifiedLast()
        {
            SkiResult[] results = new SkiResult[]
            {
                new SkiResult("A", "AUT", 40.0) { Rank = RankingUtils.DISQUALIFIED },
                new SkiResult("B", "GER", 41.0) { TimeRun2 = 39.0, TotalTime = 80.0 },
                new SkiResult("C", "ITA", 42.0) { TimeRun2 = 30.0, TotalTime = 72.0 }
            };

            RankingUtils.SortByTotalTime(results);

            Assert.Equal("C", results[0].Name);
            Assert.Equal("B", results[1].Name);
            Assert.Equal("A", results[2].Name);
        }

        [Fact]
        public void T04_AssignRanks_AssignsSameRank_ForExAequoTimes()
        {
            SkiResult[] results = new SkiResult[]
            {
                new SkiResult("A", "AUT", 40.0) { TimeRun2 = 40.0, TotalTime = 80.0 },
                new SkiResult("B", "GER", 41.0) { TimeRun2 = 39.0, TotalTime = 80.0 },
                new SkiResult("C", "ITA", 42.0) { TimeRun2 = 42.0, TotalTime = 84.0 }
            };

            RankingUtils.AssignRanks(results);

            Assert.Equal(1, results[0].Rank);
            Assert.Equal(1, results[1].Rank);
            Assert.Equal(3, results[2].Rank);
        }

        [Fact]
        public void T05_AssignRanks_SkipsDisqualifiedRunners()
        {
            SkiResult[] results = new SkiResult[]
            {
                new SkiResult("A", "AUT", 40.0) { TimeRun2 = 40.0, TotalTime = 80.0 },
                new SkiResult("B", "GER", 41.0) { Rank = RankingUtils.DISQUALIFIED }
            };

            RankingUtils.AssignRanks(results);

            Assert.Equal(1, results[0].Rank);
            Assert.Equal(RankingUtils.DISQUALIFIED, results[1].Rank);
        }

        [Fact]
        public void T06_RemoveDisqualified_FiltersOutDisqualifiedRunners()
        {
            SkiResult[] results = new SkiResult[]
            {
                new SkiResult("A", "AUT", 40.0) { Rank = 1 },
                new SkiResult("B", "GER", 41.0) { Rank = RankingUtils.DISQUALIFIED },
                new SkiResult("C", "ITA", 42.0) { Rank = 2 }
            };

            SkiResult[] filtered = RankingUtils.RemoveDisqualified(results);

            Assert.Equal(2, filtered.Length);
            Assert.Equal("A", filtered[0].Name);
            Assert.Equal("C", filtered[1].Name);
        }
    }
}
