using EspacioUsuarios;
using System.Text.Json;
using System.Net.Http;
HttpClient client = new HttpClient();
//Peticion con get
HttpResponseMessage response = await client.GetAsync("https://jsonplaceholder.typicode.com/users");
response.EnsureSuccessStatusCode();
//Deserializacion
string responseBody = await response.Content.ReadAsStringAsync();
var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true }; //Al agregar opciones en la línea del Deserialize, C# finalmente va a entender que el title que viene de internet tiene que guardarse adentro de tu propiedad Title con mayúscula. Copiá y pegá esta corrección, ejecutá el comando de nuevo, y vas a ver cómo se llenan todos los datos correctamente.
List<Usuario> ? listUsuarios = JsonSerializer.Deserialize<List<Usuario>>(responseBody, opciones);
if(listUsuarios != null && listUsuarios.Count > 0)
{
    int i;
    Console.WriteLine("--------------Lista de los primeros 5 usuarios: ------------");
    for(i=0; i < 5; i++)
    {
        Console.WriteLine("\n -----------Usuario" + i + "--------- \n Nombre: " + listUsuarios[i].name + "\n Correo: "+ listUsuarios[i].email + "\n Direccion: "+ listUsuarios[i].address.street);
    }


    //serializo la lista
    string json=JsonSerializer.Serialize(listUsuarios);
    string rutaArchivo = "Usuarios.json";
    File.WriteAllText(rutaArchivo, json);
}