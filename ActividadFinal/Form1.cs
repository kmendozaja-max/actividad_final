using System;

internal class Cita
{
  internal string Id;
  internal string Paciente;
  internal object Terapeuta;
  public string Servicio { get; internal set; }

  // Propiedades añadidas
  public DateTime FechaHora { get; set; }
  public TimeSpan Duracion { get; set; }
  public string Estado { get; set; }
}