const int NUMBERS_COUNT = 1000000;
int[] arr = CreateArray(NUMBERS_COUNT);
Console.Write("Choose sorting method 1.selection sort 2.bubble sort 3.insertion sort: ");
int input = int.Parse(Console.ReadLine());

int[] copy = new int[arr.Length];
Array.Copy(arr, copy, arr.Length);
Stopwatch watch = Stopwatch.StartNew();
switch (input)
{
    case 1: SelectionSort(copy); break;
    case 2: BubbleSort(copy); break;
    case 3: InsertionSort(copy);break;
}
watch.Stop();
Console.WriteLine($"Selection Sort: {watch.ElapsedMilliseconds} ms / {watch.ElapsedTicks} ticks");
PrintArray(copy);




int[] CreateArray(int NUMBERS_COUNT)
{
    int[] rValue = new int[1500];
    int random;
    for(int i = 0; i < rValue.Length; i++)
    {
        do
        {
            random = Random.Shared.Next(0,NUMBERS_COUNT + 1);
        }while(rValue.Contains(random));
        rValue[i] += random;
    }
    return rValue;
}

void SelectionSort(int[] arr)
{
    for(int i = 0; i < arr.Length - 1; i++)
    {

        int minIndex = i;
        for(int j = i + 1; j < arr.Length; j++)
        {
            if(arr[j] < arr[minIndex]) minIndex = j;
        }
        (arr[i], arr[minIndex]) = (arr[minIndex], arr[i]);
    }
}

void BubbleSort(int[] arr)
{
    for(int i = 0; i < arr.Length - 1; i++)
    {
        for(int j = 0; j < arr.Length - 1 - i; j++)
        {
            if(arr[j] > arr[j+1])
            {
                (arr[j],arr[j+1]) = (arr[j+1], arr[j]);
            }
        }
    }
}


void InsertionSort(int[] arr)
{
    for(int i = 1; i < arr.Length; i++)
    {
        int current = arr[i];
        int j = i - 1;
        while(j >= 0 && arr[j] > current)
        {
            arr[j+1] = arr[j];
            j--;
        }
        arr[j+1] = current;
    }
}

void PrintArray(int[] array)
{
    for(int i = 0; i < array.Length; i++)
    {
        Console.Write($" {array[i]}");
    }
}



