using System.Dynamic;
using System.Threading;

namespace BoardTest;

public static class BoardDemo
{
    public static void Run()
    {
        Console.WriteLine("Board testen, läuft automatisch!");
        Console.WriteLine("================================");

        Console.WriteLine("Board mit Titel initialisieren");
        Board.Init(10, 5, "Testboard", cellWidth: 60, cellHeight: 48, fontSize: 18);
        Thread.Sleep(2000);
        // 1.Diagonale
        for(int i = 0; i < Board.GetLength(0); i++)
        {
            for(int j = 0; j < Board.GetLength(1); j++)
            {
                if(i == j)
                {
                    Board.SetText(i,j, "x");
                }
            }
        }
        // 2. Schachbrettmuster
        bool temp = true;
        for(int i = 0; i < Board.GetLength(0); i++)
        {
            for(int j = 0; j < Board.GetLength(1); j++)
            {
                if(temp) 
                {
                    Board.SetText(i,j,"■"); temp = false;
                }
                else
                {
                    Board.SetText(i,j," "); temp = true;
                }

            }
        }
        // 3. Suchen & Hervorheben
        for(int i = 0; i < Board.GetLength(0); i++)
        {
            for(int j = 0; j < Board.GetLength(1); j++)
            {
                Board.SetText(i, j, Random.Shared.Next(0,10).ToString());
            }
        }

        var(row,col) = Board.WaitForClick();
        string num = Board.GetText(row , col);

        for(int i = 0; i < Board.GetLength(0); i++)
        {
            for(int j = 0; j < Board.GetLength(1); j++)
            {
                if(Board.GetText(i, j) == num)
                {
                    Board.SetText(i, j, num, "Red");
                }
            }
        }

        Board.Clear();
        //4. Zählerspiel
        int count = 0;

        int middleRow = Board.GetLength(0) / 2;
        int middleCol = Board.GetLength(1) / 2;

        Board.SetText(middleRow, middleCol, count.ToString(), "Red");
        while(count < 10)
        {
            Board.WaitForClick();
            Board.SetText(middleRow, middleCol, count++.ToString(), "Red");
        }
        Thread.Sleep(1000);
        Board.Exit();
    }
}
