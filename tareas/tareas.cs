using System.Xml;

namespace EspacioTarea;

public class Tarea
{
    private int userId;
    private int id;
    private string title;
    private bool completed;


    public int UserId
    {
        get => userId;
        set => userId=value;
    }
    public int Id
    {
        get => id;
        set => id=value;
    }
    public string Title
    {
        get => title;
        set => title=value;
    }
    public bool Completed
    {
        get => completed;
        set => completed=value;
    }
   /* 
   NO USAR ASI 
   public Tarea(int idUsuario, int ident,string titulo, bool completado){ En json no pueden tener otro nombre en el constructor
        userId=idUsuario;
        id=ident;
        title=titulo;
        completed=completado;
    }
    */

    public Tarea(int userId, int id, string title, bool completed)
    {
        this.userId = userId; //el this sirve pafra decir que se esta refiriendo a la propiedad del objeto, no a lo que esta recibiendo
        this.id = id;
        this.title = title;
        this.completed = completed;
    }
}