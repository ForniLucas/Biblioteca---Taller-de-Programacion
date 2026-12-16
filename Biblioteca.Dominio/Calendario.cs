using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Cálculos con días hábiles
    /// Por ahora son hábiles los días de lunes a viernes
    /// </summary>
    public class Calendario
    {

        /// <summary>
        /// Indica si una fecha es día hábil.
        /// </summary>
        public bool EsHabil(DateTime fecha)
        {
            return fecha.DayOfWeek != DayOfWeek.Saturday && fecha.DayOfWeek != DayOfWeek.Sunday;
        }

        /// <summary>
        /// Suma días hábiles a una fecha. El día de partida no se cuenta.
        /// </summary>
      
        public DateTime DiasHabiles(DateTime desde, int dias)
        {
            DateTime fecha = desde.Date;
            int sumados = 0;
            while (sumados < dias)
            {
                fecha = fecha.AddDays(1);
                if (EsHabil(fecha))
                {
                    sumados++;
                }
            }
            return fecha;
        }

        /// <summary>
        /// Cuenta los días hábiles que hay después de <paramref name="desde"/> y hasta
        /// <paramref name="hasta"/> inclusive.
        /// </summary>
      
        public int DiasHabilesEntre(DateTime desde, DateTime hasta)
        {
            int cantidad = 0;
            for (DateTime fecha = desde.Date.AddDays(1); fecha <= hasta.Date; fecha = fecha.AddDays(1))
            {
                if (EsHabil(fecha))
                {
                    cantidad++;
                }
            }
            return cantidad;
        }
    }
}
