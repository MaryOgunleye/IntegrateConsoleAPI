using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace IntegrateConsoleAPI
{
    public class ApiIntegrator
    {
        public static async Task Connect(string username)
        {
            using (HttpClient client = new HttpClient())
            {

                try
                {

                    // Define the API endpoint URL
                    string apiUrl = "https://api.agify.io/?name=" + username.Trim();

                    // Make a GET request to the API
                    HttpResponseMessage response = await client.GetAsync(apiUrl);


                    // Check if the request was successful (status code 200)
                    if (response.IsSuccessStatusCode)

                    {
                        // Read and display the response content
                        string responseBody = await response.Content.ReadAsStringAsync();

                        // convert response into jason object
                        ApiResponse ApiOutputinfo = JsonConvert.DeserializeObject<ApiResponse>(responseBody);

                        Console.WriteLine("Agify Response for " + username + responseBody);
                        Console.WriteLine();

                        Console.WriteLine("Name: " + ApiOutputinfo.Name);
                        Console.WriteLine();
                        Console.WriteLine("Age: " + ApiOutputinfo.Age);


                    }
                    else
                    {
                        Console.WriteLine(" Request failed for '{username}' with status code: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(" Error for '{username}': {ex.Message}");
                }
            }
        }
    }
}
        

  
      