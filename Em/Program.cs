using EuropeChampionship;

Game[] games = Helper.LoadRecords();
Game[] filtered = Helper.FilterByCountry("Deutschland", games);

string[] distinctCountries = Helper.GetDistinctCountries(games);
Scores[] scores =  Helper.FillScoresArray(distinctCountries);
Helper.AddGoals(games,scores);
Helper.BubbleSort(scores);

Helper.PrintScores(scores);



