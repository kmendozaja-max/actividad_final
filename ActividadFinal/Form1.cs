using System;

namespace ActividadFinal
{
    public class Cita
    {
        public string Id { get; set; }
        public string Paciente { get; set; }
        public string Terapeuta { get; set; }
        public string Servicio { get; set; }
        public DateTime FechaHora { get; set; }

        // Duración automática
        public int Duracion => Servicio switch {
            "Masaje" => 60,
            "Facial" => 45,
            "Manicura" => 30,
            _ => 0
        };

        // Estado automático
        public string Estado {
            get {
                var ahora = DateTime.Now;
                if (ahora < FechaHora) return "Vigente";
                if (ahora >= FechaHora && ahora <= FechaHora.AddMinutes(Duracion)) return "En proceso";
                return "Finalizado";
            }
        }

        // Días y horas restantes
        public string TiempoRestante {
            get {
                TimeSpan dif = FechaHora - DateTime.Now;
                return dif.TotalSeconds > 0 ? $"{dif.Days}d {dif.Hours}h" : "0d 0h";
            }
        }
    }
}