using SessionDemo.Helpers;
using SessionDemo.Helpers._02_AsyncSolution;
using System.Diagnostics;

namespace ADV04
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
			#region ex01
			//SyncDataService syncDataService = new SyncDataService();
			//         Stopwatch sw= Stopwatch.StartNew();
			//         string result01= syncDataService.FetchDataFromDatabase();
			//string result02 = syncDataService.FetchDataFromApi();
			//         string result03 = syncDataService.ProcessData(result01);
			//         sw.Stop();
			//Console.WriteLine($"sync total time : {sw.ElapsedMilliseconds}");

			//AsyncDataService asyncDataService = new AsyncDataService();
			//         sw.Restart();
			//         string async01 =await asyncDataService.FetchDataFromDatabaseAsync();
			//string async02 = await asyncDataService.FetchDataFromApiAsync();
			//string async03 = await asyncDataService.ProcessDataAsync(async01);
			//sw.Stop();

			//Console.WriteLine($"async total time : {sw.ElapsedMilliseconds}"); 
			#endregion

			#region ex02
			//	TaskExamples taskExamples = new TaskExamples();
			//await 	taskExamples.DoWorkAsync();

			//	int result =await taskExamples.CalculateAsync(10,2);

			//Task<int> firsttask = Task.Run(async () =>
			//{
			//	await Task.Delay(1000);
			//	return 42;
			//});
			//Console.WriteLine(firsttask.Status);
			//await firsttask;
			//Console.WriteLine(firsttask.Status);
			//Console.WriteLine(firsttask.IsCompleted);
			//Console.WriteLine(firsttask.Result); 
			#endregion
			#region ex03
			//Console.WriteLine($"{Environment.CurrentManagedThreadId} Beforecalling");
			//string message = await GetGreeting("mariam");
			//Console.WriteLine($"{Environment.CurrentManagedThreadId} After calling");
			//Console.WriteLine(message); 
			#endregion


			#region ex04
			//Stopwatch sw = Stopwatch.StartNew();
			//AsyncDataService asyncDataService = new AsyncDataService();
			//sw.Restart();
			//string result01= await asyncDataService.FetchDataFromDatabaseAsync();
			//string result02 = await asyncDataService.FetchDataFromApiAsync();
			//string result03 = await asyncDataService.ProcessDataAsync(result01);
			//sw.Stop();
			//Console.WriteLine($"async total time : {sw.ElapsedMilliseconds}");

			//sw.Restart();
			//Task<string> task01 = asyncDataService.FetchDataFromDatabaseAsync();
			//Task<string> task02 = asyncDataService.FetchDataFromApiAsync();
			//Task<string> task03 =  asyncDataService.ProcessDataAsync(await task01);

			//string[] result= await Task.WhenAll(task01, task02, task03);
			//Console.WriteLine($"Parllel total time : {sw.ElapsedMilliseconds}");


			//AsyncDataService asyncDataService = new AsyncDataService();
			//Task<string> download01 = asyncDataService.DownloadImageAsync("url1", 2000);
			//Task<string> download02 = asyncDataService.DownloadImageAsync("url2", 3000);
			//Task<string> download03 = asyncDataService.DownloadImageAsync("url2", 4000);
			//Task<string> winner= await Task.WhenAny(download01, download02, download03);
			//Console.WriteLine($"Winner: {await winner}"); 
			#endregion

			//try
			//{

			//	await  ThrowExceptionAsync();

			//}
			//catch(Exception ex)
			//{
			//	Console.WriteLine(ex.Message);

			//}

			//Task task01 = Task.Run(()=>throw new InvalidCastException("Error01"));
			//Task task02 = Task.Run(() => throw new ArgumentException("Error02" ));
			//Task task03= Task.Delay(1000);


			//Task alltask= Task.WhenAll(task01, task02,task03);
			//try
			//{
			//	await alltask;
			//}
			//catch(Exception ex)
			//{
			//	Console.WriteLine(ex.Message);
			//}
			//DownloadService downloadService= new DownloadService();

			//using (CancellationTokenSource cts = new CancellationTokenSource())
			//{
			//	Task downloadtask= downloadService.DownloadFileAsync("file1", cts.Token);
			//	await Task.Delay(1000);
			//	cts.Cancel();
			//}






		}


		public static async Task ThrowExceptionAsync()
		{
			await Task.Delay(1000);
			throw new InvalidOperationException("Something went wrong!");
		}

		public static async Task<string> GetGreeting(string name)
		{
			await Task.Delay(1000);
			return $"Hello, {name}!";
		}
	}
}
