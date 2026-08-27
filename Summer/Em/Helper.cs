namespace EuropeChampionship;

public static class Helper
{
    public static Game[] LoadRecords()
    {
        string[] lines = File.ReadAllLines("Games.csv");
        Game[] games = new Game[lines.Length - 1];

        for(int i = 1; i < lines.Length; i++)
        {
            string[] part = lines[i].Split(';');
            string home = part[0];
            string guest = part[1];
            int shotHome = Convert.ToInt32(part[2]);
            int shotGuest = Convert.ToInt32(part[3]);
            games[i - 1] = new Game(home, guest, shotHome, shotGuest);
        }
        return games;
    }

    public static Game[] FilterByCountry(string country, Game[] games)
    {
        int countOfGames = 0;
        for(int i = 0; i < games.Length; i++)
        {
            if(games[i].Home == country || games[i].Guest == country) 
                countOfGames++;
        }

        Game[] returnValue = new Game[countOfGames];

        int count = 0;
        for(int i = 0; i < games.Length; i++)
        {
            if(games[i].Home == country || games[i].Guest == country)
            {
                returnValue[count++] = games[i];
            } 
        }
        return returnValue;
    }
    
    public static void PrintGames(Game[] games)
    {
        if(games is null)
            throw new ArgumentNullException("There're no games");

        Console.WriteLine($"{"Home", -15} {"Guest", -15} Score");
        foreach(var game in games)
        {
            Console.WriteLine($"{game.Home, -15} {game.Guest, -15} {game.ShotHome, -3} {game.ShotGuest}");
        }
    }
    
    public static void PrintScores(Scores[] scores)
    {
        if(scores is null)
            throw new ArgumentNullException("There're no scores");
        Console.WriteLine("Top Scorers");
        Console.WriteLine("==============");
        foreach(var score in scores)
            Console.WriteLine($"{score.NrOfScores, -3} {score.Country}");

    }

    public static string[] GetDistinctCountries(Game[] games)
    {
        string[] distinctCountries = new string[games.Length * 2];
        int count = 0;

        for(int i = 0; i < games.Length; i++)
        {
            if (!ContainsCountry(distinctCountries, games[i].Home, count))
                distinctCountries[count++] = games[i].Home;

            if(!ContainsCountry(distinctCountries, games[i].Guest, count))
                distinctCountries[count++] = games[i].Guest;
        }
        string[] result = new string[count];
        Array.Copy(distinctCountries, result, count);
        return result;
    }
    
    public static bool ContainsCountry(string[] arr, string country, int count)
    {
        for(int i = 0; i < count; i++)
        {
            if(arr[i] == country) return true;
        }
        return false;
    }

    public static Scores[] FillScoresArray(string[] distinctCountries)
    {
        Scores[] scores = new Scores[distinctCountries.Length];
        for(int i = 0; i < scores.Length; i++)
        {
            scores[i] = new Scores(distinctCountries[i]);
        }
        return scores;
    }

    public static void AddGoals(Game[] games, Scores[] score)
    {
        for(int i = 0; i < score.Length; i++)
        {
            for(int j = 0; j < games.Length; j++)
            {
                if(games[j].Home == score[i].Country)
                    score[i].NrOfScores += games[j].ShotHome;

                if(games[j].Guest == score[i].Country)
                    score[i].NrOfScores += games[j].ShotGuest;    
            }
        }
    }
    
    public static void BubbleSort(Scores[] arr)
    {
        bool swapped;
        for(int i = 0; i < arr.Length - 1; i++)
        {
            swapped = false;
            for(int j = 0; j < arr.Length - i - 1; j++)
            {
                if (arr[j].NrOfScores < arr[j + 1].NrOfScores)
                {
                    var temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                    swapped = true;
                }
            }
            if(!swapped) break;
            
        }
    }
}