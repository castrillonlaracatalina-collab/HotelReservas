using System;

namespace HotelReservas
{
    public class HabitacionVIP : Reserva
    {
        public HabitacionVIP(string nombre, string documento, int numeroHabitacion,
                             DateTime fechaReserva, int duracionEstadia, decimal tarifaPorNoche,
                             string observaciones)
            : base(nombre, documento, numeroHabitacion, fechaReserva, duracionEstadia, tarifaPorNoche, observaciones, "VIP")
        {
        }

        public override decimal CalcularCostoTotal()
        {
            decimal total = base.CalcularCostoTotal();

            if (DuracionEstadia > 5)
            {
                total -= total * 0.20m;
            }

            return total;
        }
    }
}