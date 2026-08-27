using SkiResults;

const string FILE_DG1 = "results_run1.csv";
const string FILE_DG2 = "results_run2.csv";
/*
Console.WriteLine("Ski Results");
Console.WriteLine($"Durchgang 1: {FILE_DG1}");
Console.WriteLine($"Durchgang 2: {FILE_DG2}");
*/

string[] lines = File.ReadAllLines(FILE_DG1);
SkiResult[] results = Helper.ParseTheFile(lines);

lines = File.ReadAllLines(FILE_DG2);

Helper.GetSecondRunTimes(lines,results);
RankingUtils.CalculateTotalTimes(results);
RankingUtils.SortByTotalTime(results);
RankingUtils.AssignRanks(results);


int choice;
bool running = true;
do
{
    Console.WriteLine("1. Rangliste ausgeben");
    Console.WriteLine("2. Disqualifizierte Läufer ausgeben");
    Console.WriteLine("3. Disqualifizierte Läufer löschen");
    Console.WriteLine("4. Ergebnis speichern");
    Console.WriteLine("5. Programmende");
    do
    {
        
    }while(!int.TryParse(Console.ReadLine(), out choice)
    || choice < 1 || choice > 5);

    switch (choice)
    {
        case 1:
            Helper.PrintArray(results, true);
            break;
        case 2:
            Helper.PrintArray(results, false);
            break;
        case 3:
            results = RankingUtils.RemoveDisqualified(results);
            break;
        case 4:
            Helper.SaveInCsv(results);
            break;
        default:
            running = false;
            break;

    }
}while(running);




