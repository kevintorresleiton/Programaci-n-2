namespace Misistema.Modelos
{
   public class TurnoEstudio: turno
    {
        void NecesitaInternacion( paciente paciente)
        {
            if diagnostico == diagnostico.Malo
            {
                Console.WriteLine("El paciente necesita ser internado.");
            }
            if diagnostico == diagnostico.Regular
            {
                Console.WriteLine("El paciente necesita realizarse un estudio adicional.");
            }
             if diagnostico == diagnostico.Bueno
            {
                Console.WriteLine("El paciente no necesita realizarse un estudio adicional.");
            }
        }
    }
}