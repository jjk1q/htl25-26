namespace EuropeChampionship;
public record Game(
    string Home,
    string Guest,
    int ShotHome,
    int ShotGuest);

public record Scores(string Country)
{
    public int NrOfScores { get; set; }
}