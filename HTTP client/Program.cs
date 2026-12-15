using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace HTTP_client
{
    internal class Program
    {
        static readonly HttpClient client = new HttpClient();

        static async Task Main()
        {
            // Вызываtv асинхронные сетевые методы в блоке try/catch для обработки исключений.
            try
            {
                HttpResponseMessage response = await client.GetAsync("http://192.168.0.215");

                response.EnsureSuccessStatusCode();

                string responseBody = await response.Content.ReadAsStringAsync();

                
                
                Match match = Regex.Match(responseBody, "<!DOCTYPE html>");

                if (match.Success)

                {
                    string doctype = match.Value;

                    Console.WriteLine("Найдено: " + doctype);
                }

                {
                    string[] lines = responseBody.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

                    Console.WriteLine($"Количество строк: {lines.Length}");

                    


                }



            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("\nException Caught!");
                Console.WriteLine("Message :{0} ", e.Message);
            }
        }
    }
}
