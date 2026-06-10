namespace Misistema.Modelos
{
    
public class Enfermero : Persona
{
    public CategoriaEnfermero Categoria { get; set; }

    public Enfermero(string nombre, int edad, string apellido, CategoriaEnfermero categoria) : base(nombre, apellido, edad)
    {
        this.Categoria = categoria;
    }

}
}//desde aqui puedo agregar los enfermeros a la lista de enfermeros en el main, y luego asignarles tareas segun su categoria?