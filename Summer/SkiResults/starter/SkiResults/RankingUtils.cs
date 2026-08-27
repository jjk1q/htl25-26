using System;
using System.Reflection.Metadata;

namespace SkiResults
{
    public static class RankingUtils
    {
        public const int DISQUALIFIED = 999;

        /// <summary>
        /// Calculates each runner's total time from both runs. Runners without a
        /// second-run time are disqualified: <c>TimeRun2</c> and <c>TotalTime</c>
        /// are set to 0 and <c>Rank</c> is set to <see cref="DISQUALIFIED"/>.
        /// </summary>
        /// <param name="results">The results array, updated in place.</param>
        public static void CalculateTotalTimes(SkiResult[] results)
        {

            for(int i = 0; i < results.Length; i++)
            {
                if(results[i].TimeRun2 == 0)
                    results[i].TotalTime = 0;
                else
                    results[i].TotalTime = results[i].TimeRun1 + results[i].TimeRun2;
            }
            
        }

        /// <summary>
        /// Sorts the results ascending by <c>TotalTime</c>. Disqualified runners
        /// (<c>Rank == </c><see cref="DISQUALIFIED"/>) are always sorted to the end.
        /// </summary>
        /// <param name="results">The results array, sorted in place.</param>
        public static void SortByTotalTime(SkiResult[] results)
        {
            bool swapped;
            for(int i = 0; i < results.Length - 1; i++)
            {
                swapped = false;
                for(int j = 0; j < results.Length - i - 1; j++)
                {
                    if(results[j].TotalTime > results[j + 1].TotalTime && results[j + 1].TotalTime != 0 || (results[j].TotalTime == 0 && results[j + 1].TotalTime != 0) )
                    {
                        var temp = results[j];
                        results[j] = results[j + 1];
                        results[j + 1] = temp;
                        swapped = true;
                    }
                }
                if(!swapped) return;
            }
        }

        /// <summary>
        /// Assigns ranks to the results, which must already be sorted ascending by
        /// <c>TotalTime</c> (see <see cref="SortByTotalTime"/>). Runners with an
        /// equal <c>TotalTime</c> receive the same, ex-aequo rank; disqualified
        /// runners are left untouched.
        /// </summary>
        /// <param name="results">The sorted results array, updated in place.</param>
        public static void AssignRanks(SkiResult[] results)
        {
            for(int i = 0; i < results.Length; i++)
            {
                if(results[i].TimeRun2 == 0) 
                    results[i].Rank = 999;
                else if(i != 0 && results[i].TotalTime == results[i - 1].TotalTime)
                    results[i].Rank = results[i-1].Rank;
                else
                    results[i].Rank = i + 1;
            }
        }

        /// <summary>
        /// Returns a new array containing only the runners that are not disqualified.
        /// </summary>
        /// <param name="results">The results array to filter.</param>
        /// <returns>A new array with all disqualified runners removed.</returns>
        public static SkiResult[] RemoveDisqualified(SkiResult[] results)
        {
            int count = 0;
            for(int i = 0; i < results.Length; i++)
            {
                if(results[i].TimeRun2 != 0) count++; 
            }
            var returnValue = new SkiResult[count];
            count = 0;
            for(int i = 0; i < results.Length; i++)
            {
                if(results[i].TimeRun2 != 0)                    
                    returnValue[count++] = results[i];
            }
            return returnValue;
        }
    }
}
