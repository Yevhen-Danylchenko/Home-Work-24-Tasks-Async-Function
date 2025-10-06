using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home_Work_24_Tasks_Async.Models
{
    internal class MyFuncAsync
    {
        static public async Task LoadDataAsync()
        {
            Console.WriteLine("Loading data...");
            await Task.Delay(2000);
            Console.WriteLine("Data loaded");
        }

        static public async Task<string> DownLoadFileAsync(string fileName)
        {
            Console.WriteLine("Downloading file...");
            await Task.Delay(2000);
            return $"File downloaded - {fileName}";
        }

        static public async Task<string> DownLoadFromServerAsync(string serverName)
        {
            Console.WriteLine("Downloading from server...");
            await Task.Delay(new Random().Next(1000, 5000));
            return $"Data downloaded from server - {serverName}";
        }
    }
}
