using EspacioPerros;
using System.Text.Json;
using System.Net.Http;
HttpClient client = new HttpClient();
//Peticion con get
HttpResponseMessage response = await client.GetAsync("https://dog.ceo/api/breeds/list/all");
response.EnsureSuccessStatusCode();
//Deserializacion
string responseBody = await response.Content.ReadAsStringAsync();
Perros? datos = JsonSerializer.Deserialize<Perros>(responseBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

if (datos != null)
{
    // Ahora recorremos el diccionario que está dentro de 'message'
    foreach (var raza in datos.message)
    {
        Console.WriteLine($"Raza: {raza.Key}");
    }
}

    //serializo la lista
    string json=JsonSerializer.Serialize(datos);
    string rutaArchivo = "Perros.json";
    File.WriteAllText(rutaArchivo, json);
