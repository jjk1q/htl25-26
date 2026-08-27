namespace SkiResults
{
    public record SkiResult(string Country, string Name, double TimeRun1)
    {
        public double TimeRun2 { get; set; }
        public double TotalTime { get; set; }
        public int Rank { get; set; }
    }
}
