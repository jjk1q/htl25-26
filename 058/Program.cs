using System.ComponentModel;
using System.Data;

class Program
{
    /*
    1. bool array 
    */
    static void Main()
    {
        Console.Write("Wie viele Zellen belegen(max.1500): ");
        int amountOfStartPoints = 0;
        do
        {
            Console.Write("Wie viele Zellen belegen(max.1500): ");
        }while(!int.TryParse(Console.ReadLine(), out amountOfStartPoints) 
        || amountOfStartPoints < 0 || amountOfStartPoints > 1500);
        bool[,] field = FillArray(amountOfStartPoints);
        Shuffle(field);
        while (GameOfLifeRules(field))
        {
            PrintField(field);
            Thread.Sleep(500);
            Console.Clear();
        }
    }

    static bool GameOfLifeRules(bool[,] field)
    {
        int[] dx = {-1,-1,-1,0,0,1,1,1};
        int[] dy = {-1,0,1,-1,1,-1,0,1};
        bool returnValue = false;
        bool[,] temp = (bool[,])field.Clone();
        for(int y = 0; y < field.GetLength(0); y++)
        {
            for(int x = 0; x < field.GetLength(1); x++)
            {
                int count = 0;
                for(int i = 0; i < dx.Length; i++)
                {
                    int cx = dx[i] + x;
                    int cy = dy[i] + y;
                    if(cx >= 0 && cx < field.GetLength(1) && cy >= 0 && cy < field.GetLength(0) && field[cy,cx])
                        count++;
                }
                if(field[y,x] && (count < 2 || count > 3)) 
                {
                    returnValue = true;
                    temp[y,x] = false;
                }
                else if(!field[y,x] && count == 3)
                {
                    temp[y,x] = true; 
                    returnValue = true;
                } 
                    
            }
        }
        Array.Copy(temp, field, field.Length);
        return returnValue;
    }

    static void PrintField(bool[,] field)
    {
        for(int i = 0; i < field.GetLength(0); i++)
        {
            for(int j = 0; j < field.GetLength(1); j++)
            {
                Console.Write(field[i,j] ? "x" : " ");
            }
        }
        Console.WriteLine();
        
    }
    static bool[,] FillArray(int amount)
    {
        int count = 0;
        bool[,] field = new bool[79,20];//79 - y, 20 - x

        for(int i = 0; i < field.GetLength(0); i++)
        {
            for(int j = 0; j < field.GetLength(1); j++)
            {
                field[i, j] = true;
                count++;
                if(count == amount) 
                {
                    return field;
                }
            }
            
        }
        return field;
    }
    
    static void Shuffle<T>(T[] arr)
    {
        for(int i = arr.Length - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i+1);
            (arr[j], arr[i]) = (arr[i], arr[j]);
        }
    }

    static void Shuffle<T>(T[,] arr)
    {
        int rows = arr.GetLength(0);
        int cols = arr.GetLength(1);
        int total = rows * cols;

        T[] flat = new T[total];
        for(int row = 0; row < rows; row++)
            for(int col = 0; col < cols; col++)
                flat[row * cols +col] = arr[row,col];
        
        Shuffle(flat);

        for(int row = 0; row < rows; row++)
            for(int col = 0; col < cols; col++)
                arr[row, col] = flat[row * cols + col]; 
    }

    static void PrintArray<T>(T[,] arr)
    {
        for(int i = 0; i < arr.GetLength(0);i++)
            for(int j = 0; j < arr.GetLength(1); j++)
                Console.WriteLine(arr[i,j]);
    }
}