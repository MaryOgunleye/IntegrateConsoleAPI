using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Policy;
using System.IO;
using Newtonsoft.Json;
using System.Diagnostics;

namespace IntegrateConsoleAPI
{
    public class ApiIPIntegrator
    {
        private static readonly object responseBody;
        private static readonly object username;

        public static async Task Connect(string username)
        {

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    // Define the API endpoint URL
                    string apiIpUrl = "https://api.aruljohn.com/ip";

                    // Make a GET request to the API
                    HttpResponseMessage response = await client.GetAsync(apiIpUrl);


                    // Check if the request was successful (status code 200)
                    if (response.IsSuccessStatusCode)

                    {
                        // Read and display the response content
                        string responseBody = await response.Content.ReadAsStringAsync();


                        // No conversion needed as it is written in a simple text
                        Console.WriteLine("We can also calculate the IP address of this device (press 'b' then enter to exit or 'enter' to continue");
                        string IpResponse = Console.ReadLine();
                        if (IpResponse == "b")
                            Console.WriteLine("IP address Unidentified");
                        // Allow the user option to Discolse IP address

                        else


                            Console.WriteLine(username + "'s " + "IP Address: " + responseBody);
                        Console.WriteLine();

                    }
                    else
                    {
                        Console.WriteLine("API request failed with status code: " + response.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred: " + ex.Message);
                }
            }
        }


        public class ApiLogger
        {
            public static async Task DownloadFile(string url, string username)
            {
                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        HttpResponseMessage response = await client.GetAsync(url);

                        if (response.IsSuccessStatusCode)
                        {
                            string responseBody = await response.Content.ReadAsStringAsync();
                            Console.WriteLine("Raw API Response: {responseBody}");

                            string filePath = @"C:\Users\hp\OneDrive - De Montfort University\Documents\IntegrateConsoleAPI\fileUrl.txt";
                            string logEntry = "{DateTime.Now}: {username} called API at {url}. Response: {responseBody}{Environment.NewLine}";

                            Console.WriteLine("Logging to file...");
                            File.AppendAllText(filePath, logEntry);
                            Console.WriteLine($" Logged to {filePath}");
                        }
                        else
                        {
                            Console.WriteLine($" API request failed with status code: {response.StatusCode}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error occurred: {ex.Message}");
                    }
                }
            }
        }
    }
}
            