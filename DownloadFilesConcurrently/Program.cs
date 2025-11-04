using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace DownloadFilesConcurrently
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Step 1: List of URLs
            List<string> urls = new List<string>
            {
                "https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf",
                "https://picsum.photos/300", // reliable random image
                "https://jsonplaceholder.typicode.com/posts/1"
            };

            using HttpClient client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(20); // avoid hanging forever
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

            Stopwatch stopwatch = Stopwatch.StartNew();
            List<Task> downloadTasks = new List<Task>();
            int fileNumber = 1;

            Console.WriteLine("Starting downloads...\n");

            // Step 2: Create and start download tasks
            foreach (var url in urls)
            {
                string extension = GetFileExtension(url);
                string fileName = $"File{fileNumber++}{extension}";
                downloadTasks.Add(DownloadFileAsync(url, fileName, client));
            }

            // Step 3: Wait for all downloads to complete
            await Task.WhenAll(downloadTasks);

            stopwatch.Stop();
            Console.WriteLine($"\n All files downloaded successfully in {stopwatch.ElapsedMilliseconds} ms");

            // Step 4: Optional - keep console open for viewing
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static async Task DownloadFileAsync(string url, string fileName, HttpClient client)
        {
            try
            {
                Console.WriteLine($"Downloading {url} ...");
                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                byte[] fileBytes = await response.Content.ReadAsByteArrayAsync();
                await File.WriteAllBytesAsync(fileName, fileBytes);

                Console.WriteLine($"{fileName} downloaded ({fileBytes.Length} bytes)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Failed to download {url}: {ex.Message}");
            }
        }

        static string GetFileExtension(string url)
        {
            if (url.EndsWith(".pdf")) return ".pdf";
            if (url.EndsWith(".png")) return ".png";
            if (url.EndsWith(".jpg") || url.EndsWith(".jpeg")) return ".jpg";
            if (url.Contains("jsonplaceholder")) return ".json";
            return ".dat";
        }
    }
}
