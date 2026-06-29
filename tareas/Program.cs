using EspacioTarea;
using System.Text.Json;
using System.Net.Http;
HttpClient client = new HttpClient();
//Peticion con get
HttpResponseMessage response = await client.GetAsync("https://jsonplaceholder.typicode.com/todos/");
response.EnsureSuccessStatusCode();
//Deserializacion
string responseBody = await response.Content.ReadAsStringAsync();
Console.WriteLine(responseBody);
var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true }; //Al agregar opciones en la línea del Deserialize, C# finalmente va a entender que el title que viene de internet tiene que guardarse adentro de tu propiedad Title con mayúscula. Copiá y pegá esta corrección, ejecutá el comando de nuevo, y vas a ver cómo se llenan todos los datos correctamente.
List<Tarea> ? listTarea = JsonSerializer.Deserialize<List<Tarea>>(responseBody, opciones);
if(listTarea != null && listTarea.Count > 0)
{
        
    Console.WriteLine(listTarea[0].UserId);
    Console.WriteLine(listTarea[0].Id);
    Console.WriteLine(listTarea[0].Title);
    Console.WriteLine(listTarea[0].Completed);
    int longitudLista=listTarea.Count;
    int i;
    Console.WriteLine("--------------Lista de tareas: ------------");
    for(i=0; i < longitudLista; i++)
    {
        Console.WriteLine("\n -----------Tarea" + i + "--------- \n Titulo: " + listTarea[i].Title + "\n Estado: "+ listTarea[i].Completed);
    }
    Console.WriteLine("Filtrando por tareas pendientes y realizadas: ");
    Console.WriteLine("Tareas pendientes: ");

    for(i=0; i<longitudLista; i++)
    {
        if (listTarea[i].Completed == false)
        {
            Console.WriteLine("\n -----------Tarea" + i + "--------- \n Titulo: " + listTarea[i].Title + "\n Estado: "+ listTarea[i].Completed);
        }
    }


    Console.WriteLine("Tareas realizadas: ");

    for(i=0; i<longitudLista; i++)
    {
        if (listTarea[i].Completed == true)
        {
            Console.WriteLine("\n -----------Tarea" + i + "--------- \n Titulo: " + listTarea[i].Title + "\n Estado: "+ listTarea[i].Completed);
        }
    }

    //serializo la lista
    string json=JsonSerializer.Serialize(listTarea);
    string rutaArchivo = "tareas.json";
    File.WriteAllText(rutaArchivo, json);
}