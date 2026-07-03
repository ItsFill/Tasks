using System;

class Program
{
    static void Main(string[] args)
    {
        //Example 1
        Console.WriteLine("Example 1:");
        Task t1 = new Task(PrintDate);
        t1.Start();
        TaskFactory tf = new TaskFactory();
        tf.StartNew(PrintDate);
        Task.Run(PrintDate);
        Console.ReadLine();
        
        Console.WriteLine("\nExample 2 and 3:");
        Task t2 = new Task(() => FindAndPrintPrimes(0, 1000));
        t2.Start();
        t2.Wait();

        List<Task> tasks = new List<Task>(4);
        int[] arr = { 23, 7, 45, 89, 12, 56, 34, 78, 91, 3, 64, 18, 50, 82, 41 };
        tasks[0] = new Task(() => ArrMin(arr));
        tasks[1] = new Task(() => ArrMax(arr));
        tasks[2] = new Task(() => ArrAvg(arr));
        tasks[3] = new Task(() => ArrSum(arr));

        int[] results = new int[4];
        
        foreach (var task in tasks)
        {
            task.Start();
            for (int i = 0; i < results.Length; i++ )
            {
                results[i] = int.Parse(task.ToString());
            }
        }

        foreach (var result in results)
        {
            Console.WriteLine(result);
        }
        
        List<int> initialList = new List<int> { 9, 3, 5, 3, 1, 9, 7, 5, 8, 2, 1 };

        Task<List<int>> task1 = Task.Run(() =>
        {
            List<int> result = initialList.Distinct().ToList();

            return result;
        });
        
        Task<List<int>> task2 = task1.ContinueWith(antecedent =>
        {
            List<int> sortedList = antecedent.Result;
            sortedList.Sort();
            
            return sortedList;
        });

        Task task3 = task2.ContinueWith(antecedent =>
        {
            List<int> binaryList = antecedent.Result;

            Console.WriteLine($"Sorted list without duplicates: {string.Join(", ", binaryList)}");
            
            Console.Write("Enter a number for binary search: ");
            int n = int.Parse(Console.ReadLine());

            int index = binaryList.BinarySearch(n);

            if (index >= 0)
            {
                Console.WriteLine($"Element {n} found! Its index in the new list is: {index}");
            }
            else
            {
                Console.WriteLine($"Element {n} was not found in the list.");
            }
        });
        
        task3.Wait();
    }
    
    static void PrintDate()
    {
        DateTime date = DateTime.Now;
        Console.WriteLine(date);
    }

    static void FindAndPrintPrimes(int start, int end)
    {
        if (start > end) return;
        for (int i = start; i <= end; i++)
        {
            if (IsPrime(i))
            {
                Console.Write(i + " ");
            }
        }
    }
    
    static bool IsPrime(int number)
    {
        if (number < 2) return false;
        for (int i = 2; i * i <= number; i++)
        {
            if (number % i == 0)  return false;
        }
        return true;
    }

    static int ArrMin(int[] arr)
    {
        int min = arr[0];
        foreach (int i in arr)
        {
            if (min > i)
            {
                min = i;
            }
        }
        return min;
    }

    static int ArrMax(int[] arr)
    {
        int max = arr[0];
        foreach (int i in arr)
        {
            if (max < i)
            {
                max = i;
            }
        }
        return max;
    }
    
    static int ArrAvg(int[] arr)
    {
        int avg = 0;
        foreach (int i in arr)
        {
            avg += i;
        }
        avg /= arr.Length;
        return avg;
    }

    static int ArrSum(int[] arr)
    {
        int sum = 0;
        foreach (int i in arr)
        {
            sum += i;
        }
        return sum;
    }
}