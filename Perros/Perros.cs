namespace EspacioPerros;

public class Perros // Esto es lo que recibe el JSON
{
    // Dictionary<string, List<string>> porque las razas son claves 
    // y la lista de sub-razas es el valor.
    public Dictionary<string, List<string>> message { get; set; } 
    public string status { get; set; }
}