using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Reglas del puntaje, cuántos días puede durar un préstamo según el puntaje
    /// y cuántos puntos da o quita una devolución.
    /// </summary>
    public class ReglaPuntaje
    {
        private readonly int diasBase = 5;
        private readonly int diasMaximos = 15;
        private readonly int puntosPorDia = 5;
        private readonly int puntosDevolucionCorrecta = 5;
        private readonly int penalidadMalEstado = 10;
        private readonly int penalidadPorDiaDeMora = 2;

        /// <summary>
        /// Calcula la duración máxima de un préstamo: 5 días hábiles más 1 por cada 5 puntos,
        /// sin pasar de 15. Con puntaje negativo, 5.
        /// </summary>

        public int CalcularCantidadDias(int puntaje)
        {
            if (puntaje < 0)
            {
                return diasBase;
            }
            return Math.Min(diasMaximos, diasBase + puntaje / puntosPorDia);
        }

        /// <summary>
        /// Calcula los puntos de una devolución: +5 si es a tiempo y en buen estado; si no,
        /// −10 por mal estado y −2 por cada día hábil de mora.
        /// </summary>

        public int CalcularPuntos(int diasMora, bool buenEstado)
        {
            if (diasMora == 0 && buenEstado)
            {
                return puntosDevolucionCorrecta;
            }

            int puntos = -diasMora * penalidadPorDiaDeMora;
            if (!buenEstado)
            {
                puntos -= penalidadMalEstado;
            }
            return puntos;
        }
    }
}
