
// using System;
// using System.Threading;

// class Program
// {
//     static void Main()
//     {
//         PrintNumbers();
//         PrintAlphabets();

//         Console.WriteLine("Main method completed");
//     }

//     static void PrintNumbers()
//     {
//         for (int i = 1; i <= 5; i++)
//         {
//             Console.WriteLine("Number: " + i);
//             Thread.Sleep(500);
//         }
//     }

//     static void PrintAlphabets()
//     {
//         for (char c = 'A'; c <= 'E'; c++)
//         {
//             Console.WriteLine("Alphabet: " + c);
//             Thread.Sleep(500);
//         }
//     }
// }

//using multithread

// using System;
// using System.Threading;

// class Program
// {
//     static void Main()
//     {
//         Thread t1 = new Thread(PrintNumbers);
//         Thread t2 = new Thread(PrintAlphabets);

//         t1.Start();
//         t2.Start();

//         Console.WriteLine("Main thread is running");

//         t1.Join();
//         t2.Join();

//         Console.WriteLine("All threads completed");
//     }

//     static void PrintNumbers()
//     {
//         for (int i = 1; i <= 5; i++)
//         {
//             Console.WriteLine("Number: " + i);
//             Thread.Sleep(500);
//         }
//     }

//     static void PrintAlphabets()
//     {
//         for (char c = 'A'; c <= 'E'; c++)
//         {
//             Console.WriteLine("Alphabet: " + c);
//             Thread.Sleep(500);
//         }
//     }
// }

// parameterized thread start 

// using System;
// using System.Threading;

// class Program
// {
//     static void Main()
//     {
//         Thread t1 = new Thread(PrintStudent);

//         t1.Start("Rahul");

//         t1.Join();
//     }

//     static void PrintStudent(object? name)
//     {
//         Console.WriteLine("Student Name: " + name);
//     }


// }


//background thread

// using System;
// using System.Threading;

// class Program
// {
//     static void Main()
//     {
//         Thread t1 = new Thread(DoWork);

//         Console.WriteLine(t1.IsBackground);

//         t1.Start();
//         Console.WriteLine("Main method completed");
//     }

//     static void DoWork()
//     {
//         for (int i = 1; i <= 10; i++)
//         {
//             Console.WriteLine("Working: " + i);
//             // Thread.Sleep(1000);
//         }
//     }
// }

// race condition 

using System;
using System.Threading;

class Program
{
    static int counter = 0;

    static void Main()
    {
        Thread t1 = new Thread(Increment);
        Thread t2 = new Thread(Increment);

        t1.Start();
        
  
        t2.Start();

   

        Console.WriteLine("Final Counter: " + counter);
    }

    static void Increment()
    {
        for (int i = 0; i < 100000; i++)
        {
            counter++;
        }
    }
}
