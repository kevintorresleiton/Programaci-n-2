namespace Misistema.Modelos{
    public class Consulta: IiCita
    {
       void NecesitaEstudio()
       {
        if (Fecha < DateTime.Now + TimeSpan.FromDays(30))
        {
            Console.WriteLine("El paciente necesita realizarse un estudio.");
        }
       }    
    }
}