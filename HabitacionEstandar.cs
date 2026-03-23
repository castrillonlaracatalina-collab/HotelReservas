using System;

namespace HotelReservas
{
    public class HabitacionEstandar : Reserva
    {
        public HabitacionEstandar(string nombre, string documento, int numeroHabitacion,
                                  DateTime fechaReserva, int duracionEstadia, decimal tarifaPorNoche,
                                  string observaciones)
            : base(nombre, documento, numeroHabitacion, fechaReserva, duracionEstadia, tarifaPorNoche, observaciones, "Estándar")
        {
        }
    }
}