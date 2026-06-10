namespace Misistema.Modelos
{
    public abstract class Persona 
    {
        protected string Nombre {get; set;}
        protected string Apellido {get; set;}
        protected int Edad{get; set;}
    

        protected Persona(string nombre, string apellido, int edad)
        {
            Nombre = nombre;
            Apellido = apellido;
            Edad = edad;
        }
        public virtual void Saludar()
        {
            Console.WriteLine($"Hola, mi nombre es {Nombre} {Apellido} y tengo {Edad} años.");
        }
    }
}