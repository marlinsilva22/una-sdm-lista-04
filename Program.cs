using System.Text.Json;

class Program
{
    private static readonly HttpClient client = new HttpClient();

    static async Task Main(string[] args)
    {
        await GetAdviceAsync();
    }

    static async Task GetAdviceAsync()
    {
        string url = "https://api.adviceslip.com/advice";

        try
        {
            HttpResponseMessage response = await client.GetAsync(url);

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            var adviceResponse = JsonSerializer.Deserialize<AdviceResponse>(json);

            if (adviceResponse?.slip?.advice != null)
            {
                Console.WriteLine("Conselho de Hoje:");
                Console.WriteLine(adviceResponse.slip.advice);
            }
            else
            {
                Console.WriteLine("Não foi possível obter o conselho.");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine("Erro na requisição HTTP:");
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro inesperado:");
            Console.WriteLine(ex.Message);
        }
    }
}

public class AdviceResponse
{
    public Slip? slip { get; set; }
}

public class Slip
{
    public int id { get; set; }
    public string? advice { get; set; }
}