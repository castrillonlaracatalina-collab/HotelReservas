using System;

namespace HotelReservas
{
    public class Reserva
    {
        public string NombreCliente { get; set; }
        public string DocumentoCliente { get; set; }
        public int NumeroHabitacion { get; set; }
        public DateTime FechaReserva { get; set; }
        public int DuracionEstadia { get; set; }
        public decimal TarifaPorNoche { get; set; }
        public string Observaciones { get; set; }
        public string TipoHabitacion { get; set; }

        public Reserva(string nombre, string documento, int numeroHabitacion, DateTime fechaReserva,
                       int duracionEstadia, decimal tarifaPorNoche, string observaciones, string tipoHabitacion)
        {
            NombreCliente = nombre;
            DocumentoCliente = documento;
            NumeroHabitacion = numeroHabitacion;
            FechaReserva = fechaReserva;
            DuracionEstadia = duracionEstadia;
            TarifaPorNoche = tarifaPorNoche;
            Observaciones = observaciones;
            TipoHabitacion = tipoHabitacion;
        }

        public virtual decimal CalcularCostoTotal()
        {
            return TarifaPorNoche * DuracionEstadia;
        }

        public DateTime FechaSalida()
        {
            return FechaReserva.AddDays(DuracionEstadia);
        }
    }
}