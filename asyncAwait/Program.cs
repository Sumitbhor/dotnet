using System;
using System.Threading;
using System.Threading.Tasks;


class Program
{
    static async Task Main()
    {
        Console.WriteLine(
        $"Main Thread: {Thread.CurrentThread.ManagedThreadId}");

        await DownloadDataAsync();

        Console.WriteLine(
        $"Main Completed Thread: {Thread.CurrentThread.ManagedThreadId}");
    }


    static async Task DownloadDataAsync()
    {
        Console.WriteLine(
        $"Download Started Thread: {Thread.CurrentThread.ManagedThreadId}");

        await Task.Delay(5000);

        Console.WriteLine(
        $"Download Finished Thread: {Thread.CurrentThread.ManagedThreadId}");
    }
}