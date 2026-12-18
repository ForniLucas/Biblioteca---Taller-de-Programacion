using System;
using System.Drawing;
using System.Windows.Forms;

namespace Biblioteca.UI.Estilo
{
    /// <summary>
    /// Centraliza los colores para que todas las pantallas se vean consistentes.estilo Sci-Hub
    /// </summary>
    public static class Tema
    {
        #region Paleta (valores del tema del PowerPoint)

        /// <summary>Rojo principal (dk1 / hlink del tema, #890000). Menú, títulos y botones primarios.</summary>
        public static readonly Color Rojo = Color.FromArgb(0x89, 0x00, 0x00);

        /// <summary>Rojo profundo (accent6, #660000). Hover y botón de menú activo.</summary>
        public static readonly Color RojoProfundo = Color.FromArgb(0x66, 0x00, 0x00);

        /// <summary>Rojo vivo (accent5, #CC0000). Errores y avisos urgentes.</summary>
        public static readonly Color RojoVivo = Color.FromArgb(0xCC, 0x00, 0x00);

        /// <summary>Rojo suave (accent4, #E06666). Advertencias.</summary>
        public static readonly Color RojoSuave = Color.FromArgb(0xE0, 0x66, 0x66);

        /// <summary>Rosa (accent3, #F4CCCC). Selección y filas destacadas.</summary>
        public static readonly Color Rosa = Color.FromArgb(0xF4, 0xCC, 0xCC);

        /// <summary>Crema (lt1, #E2D5C3). Fondo general de las pantallas.</summary>
        public static readonly Color Crema = Color.FromArgb(0xE2, 0xD5, 0xC3);

        /// <summary>Crema de tarjeta (accent1, #E3D4C4). Cabecera y filas alternas.</summary>
        public static readonly Color CremaTarjeta = Color.FromArgb(0xE3, 0xD4, 0xC4);

        /// <summary>Papel (#F5EFE6, tono derivado más claro del crema). Tarjetas y campos de texto.</summary>
        public static readonly Color Papel = Color.FromArgb(0xF5, 0xEF, 0xE6);

        /// <summary>Arena (accent2, #B4A794). Bordes y líneas divisorias.</summary>
        public static readonly Color Arena = Color.FromArgb(0xB4, 0xA7, 0x94);

        /// <summary>Gris (dk2, #595959). Texto de cuerpo.</summary>
        public static readonly Color Gris = Color.FromArgb(0x59, 0x59, 0x59);

        /// <summary>Turquesa (folHlink, #0097A7). Acento informativo, usar con moderación.</summary>
        public static readonly Color Turquesa = Color.FromArgb(0x00, 0x97, 0xA7);

        #endregion

        #region Tipografías

        // La aplicación usa cuatro tamaños de letra, y nada más:
        // - Georgia 20, negrita: el título de la pantalla (en la barra de arriba) y el dato principal;
        // - Georgia 14, negrita: los títulos de sección;
        // - Segoe UI 10: el texto, los campos y los botones;
        // - Segoe UI 9: las etiquetas de los campos y las aclaraciones.
        // Los diseñadores escriben estos mismos valores. La única excepción es la marca del login.

        /// <summary>Texto normal (Segoe UI 10).</summary>
        public static readonly Font Cuerpo = new Font("Segoe UI", 10F);

        /// <summary>Encabezados de grilla y textos destacados (Segoe UI 10, negrita).</summary>
        public static readonly Font Encabezado = new Font("Segoe UI", 10F, FontStyle.Bold);

        /// <summary>Aclaraciones (Segoe UI 9).</summary>
        public static readonly Font Chico = new Font("Segoe UI", 9F);

        /// <summary>Etiquetas de los campos y aclaraciones que tienen que destacarse (Segoe UI 9, negrita).</summary>
        public static readonly Font Etiqueta = new Font("Segoe UI", 9F, FontStyle.Bold);

        #endregion

        /// <summary>
        /// Aplica el estilo de la aplicación a una grilla
        /// </summary>

        public static void EstilarGrilla(DataGridView grilla)
        {
            grilla.EnableHeadersVisualStyles = false;
            grilla.BackgroundColor = Papel;
            grilla.BorderStyle = BorderStyle.None;
            grilla.GridColor = Arena;
            grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grilla.ColumnHeadersHeight = 38;
            grilla.RowTemplate.Height = 32;

            grilla.ColumnHeadersDefaultCellStyle.BackColor = Rojo;
            grilla.ColumnHeadersDefaultCellStyle.ForeColor = Crema;
            grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Rojo;
            grilla.ColumnHeadersDefaultCellStyle.Font = Encabezado;
            grilla.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            grilla.DefaultCellStyle.BackColor = Papel;
            grilla.DefaultCellStyle.ForeColor = Gris;
            grilla.DefaultCellStyle.Font = Cuerpo;
            grilla.DefaultCellStyle.SelectionBackColor = Rosa;
            grilla.DefaultCellStyle.SelectionForeColor = RojoProfundo;
            grilla.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            grilla.AlternatingRowsDefaultCellStyle.BackColor = CremaTarjeta;
        }

        /// <summary>
        /// Hace que los botones de una pantalla se vean apagados mientras están deshabilitados
        /// </summary>
      
        public static void PrepararBotones(Control contenedor)
        {
            foreach (Control control in contenedor.Controls)
            {
                Button boton = control as Button;
                if (boton != null && boton.FlatStyle == FlatStyle.Flat)
                {
                    ApagarAlDeshabilitar(boton);
                }
                PrepararBotones(control);
            }
        }

        private static void ApagarAlDeshabilitar(Button boton)
        {
            Color fondo = boton.BackColor;
            Color borde = boton.FlatAppearance.BorderColor;
            int grosor = boton.FlatAppearance.BorderSize;
            EventHandler aplicar = (s, e) =>
            {
                boton.BackColor = boton.Enabled ? fondo : CremaTarjeta;
                boton.FlatAppearance.BorderColor = boton.Enabled ? borde : Arena;
                boton.FlatAppearance.BorderSize = boton.Enabled ? grosor : 1;
            };
            boton.EnabledChanged += aplicar;

            aplicar(boton, EventArgs.Empty);
        }

        /// <summary>
        /// Marca visualmente un botón del menú lateral como activo o inactivo.
        /// </summary>

        public static void MarcarBotonMenu(Button boton, bool activo)
        {
            boton.BackColor = activo ? RojoProfundo : Rojo;
            boton.ForeColor = activo ? Color.White : Crema;
        }
    }
}
