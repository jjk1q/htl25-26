using System;

namespace SkiResults
{
    public static class TimeUtils
    {
        /// <summary>
        /// Parses a ski time in the format "SS.ff" or "M:SS.ff" into a total time in seconds.
        /// </summary>
        /// <param name="timeString">The time as read from the csv file, e.g. "46.70" or "1:40.70".</param>
        /// <returns>The total time in seconds, e.g. 46.7 or 100.7.</returns>
        public static double ParseTime(string timeString)
        {
            string parseValue = "";
            
            for(int i = 0; i < timeString.Length; i++)
            {
                if(timeString[i] == '.')
                    parseValue += ',';
                else
                    parseValue += timeString[i];
            }
            if (timeString.Contains(':'))
            {
                string[] time = parseValue.Split(':');
                parseValue = "";
                parseValue += double.Parse(time[0]) * 60 + double.Parse(time[1]); 
            }
            
            return double.Parse(parseValue);
        }
    }
}
