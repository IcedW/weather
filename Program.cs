namespace weather
{
    using System.Text;
    using System.Text.Json;

    class Program
    {
        static async Task Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Вкажіть назву міста: ");
            var city = Console.ReadLine();

            string url = $"https://wttr.in/{city}?format=j1";

            try
            {
                using var client = new HttpClient();
                var response = await client.GetAsync(url);

                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                using JsonDocument doc = JsonDocument.Parse(json);

                var current = doc.RootElement
                    .GetProperty("current_condition")[0];

                string temp = current.GetProperty("temp_C").GetString();
                string wind = current.GetProperty("windspeedKmph").GetString();
                string humidity = current.GetProperty("humidity").GetString();

                Console.WriteLine($"{temp} °C");
                Console.WriteLine($"{wind} km/h");
                Console.WriteLine($"{humidity}%");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}
