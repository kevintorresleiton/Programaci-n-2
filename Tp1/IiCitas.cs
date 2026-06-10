public interface IiCita
{
    Lugar {get; set;}
    dateTime Fecha {get; set;}
    only TimeOnly Hora {get; set;}
    void AgendarTurno();
    void SolicitarTurno();
    void ConfirmarTurno();
    void CancelarTurno();

}