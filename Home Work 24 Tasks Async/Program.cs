using System;
using System.Threading.Tasks;

namespace Home_Work_24_Tasks_Async.Models
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var data1 = MyFuncAsync.LoadDataAsync();
            var data2 = MyFuncAsync.LoadDataAsync();
            var data3 = MyFuncAsync.LoadDataAsync();

            await Task.WhenAll(data1, data2, data3);
            Console.WriteLine("All data loaded");

            var dataTask = MyFuncAsync.DownLoadFileAsync("file1");
            var dataTask2 = MyFuncAsync.DownLoadFileAsync("file2");
            var dataTask3 = MyFuncAsync.DownLoadFileAsync("file3");

            string[] data = await Task.WhenAll(dataTask, dataTask2, dataTask3);
            foreach (var d in data)
            {
                Console.WriteLine(d);
            }

            var serverTask1 = MyFuncAsync.DownLoadFromServerAsync("Server1");
            var serverTask2 = MyFuncAsync.DownLoadFromServerAsync("Server2");
            var serverTask3 = MyFuncAsync.DownLoadFromServerAsync("Server3");

            while (!serverTask1.IsCompleted || !serverTask2.IsCompleted || !serverTask3.IsCompleted)
            {
                Console.Write(".");

            }

            await Task.WhenAny(serverTask1, serverTask2, serverTask3);
            Console.WriteLine($"First completed: {(serverTask1.IsCompletedSuccessfully ? await serverTask1 : serverTask2.IsCompletedSuccessfully ? await serverTask2 : await serverTask3)}");

        }
    }
}
