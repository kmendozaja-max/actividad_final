using System;

namespace proyectofinal_spa
{
    internal class Cita
    {
        internal string Id;
        internal string Paciente;
        internal object Terapeuta;
        internal DateTime FechaHora;

        public string Servicio { get; internal set; }
    }
}