namespace SkiResults
{
    public static class Helper
    {
        public static SkiResult[] ParseTheFile(string[] lines)
        {
            SkiResult[] result = new SkiResult[lines.Length - 1];
            for(int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(';');
                result[i - 1] = new SkiResult(parts[0], parts[1], TimeUtils.ParseTime(parts[2]));
            }
            return result;
        }

        public static int GetNameIndex(string name, SkiResult[] results)
        {
            for(int i = 0; i < results.Length; i++)
            {
                if(name == results[i].Name) return i;
            }
            return -1;
        }

        public static void GetSecondRunTimes(string[] lines, SkiResult[] results)
        {
            for(int i = 1; i < lines.Length; i++)
            {
                string[] part = lines[i].Split(';');
                int index = GetNameIndex(part[1], results);
                if(index == -1)
                    throw new ArgumentException("Name wasn't found");
                results[index].TimeRun2 = TimeUtils.ParseTime(part[2]);
            }
        }

        public static void PrintArray(SkiResult[] arr, bool showAll)
        {
            Console.WriteLine($"{"Country", -3} {"Name", -23} {"TimeRun1", -1} {"TimeRun2", -4} {"TotalTime", -1} {"Rank"}");
                foreach(var a in arr)
                {
                    if(showAll)
                        Console.WriteLine($"{a.Country, -3}: {a.Name, -29} {a.TimeRun1,-9:F2} {a.TimeRun2, -9:F2} {a.TotalTime, -5:F2} {a.Rank, -3}");
                    else if(a.TimeRun2 == 0)
                    {
                        Console.WriteLine($"{a.Country, -3}: {a.Name, -29} {a.TimeRun1,-9:F2} {a.TimeRun2, -9:F2} {a.TotalTime, -5:F2} {a.Rank, -3}");
                    }
                }
            
            
        }

        public static void SaveInCsv(SkiResult[] results)
        {
            string[] lines = new string[results.Length + 1];
            lines[0] = "Rank;Name;Land;DG1;DG2;Gesamt";
            for(int i = 0; i < results.Length; i++)
            {
                lines[i + 1] = $"{results[i].Rank};{results[i].Name};{results[i].Country};{results[i].TimeRun1:F2};{results[i].TimeRun2:F2};{results[i].TotalTime:F2}";
            }
            File.WriteAllLines("results.csv", lines);
        }
    }
}