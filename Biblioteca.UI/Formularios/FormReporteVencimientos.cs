using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Biblioteca.Dominio;
using Biblioteca.Servicios;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Reporte de préstamos que vencen en los próximos 7 días.
    /// </summary>
    public partial class FormReporteVencimientos : Form
    {
        private readonly ServicioPrestamo servicioPrestamo;

        /// <summary>Para mostrar cuántos días hábiles faltan para cada vencimiento.</summary>
        private readonly Calendario calendario = new Calendario();

        /// <summary>
        /// Crea la pantalla del reporte y carga los préstamos próximos a vencer.
        /// </summary>
        /// <param name="servicioPrestamo">Servicio de préstamos.</param>
        public FormReporteVencimientos(ServicioPrestamo servicioPrestamo)
        {
            InitializeComponent();
            this.servicioPrestamo = servicioPrestamo;
            Tema.EstilarGrilla(dgvVencimientos);
            CargarReporte();
        }

        private void CargarReporte()
        {
            dgvVencimientos.Rows.Clear();
            List<Prestamo> prestamos = servicioPrestamo.ObtenerProximosAVencer();
            foreach (Prestamo prestamo in prestamos)
            {
                dgvVencimientos.Rows.Add(prestamo.Usuario.Apellido + ", " + prestamo.Usuario.Nombre, prestamo.Usuario.Email,
                    prestamo.Ejemplar.Libro.Titulo, prestamo.Ejemplar.Id, prestamo.FechaInicio.ToString("dd/MM/yyyy"),
                    prestamo.FechaVencimiento.ToString("dd/MM/yyyy"), calendario.DiasHabilesEntre(DateTime.Today, prestamo.FechaVencimiento));
            }
            dgvVencimientos.ClearSelection();
            lblTotal.Text = prestamos.Count == 1 ? "1 préstamo" : prestamos.Count + " préstamos";
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarReporte();
        }

        private void dgvVencimientos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Las filas que vencen en 2 días hábiles o menos se pintan de rosa.
            if (e.RowIndex < 0)
            {
                return;
            }
            object valor = dgvVencimientos.Rows[e.RowIndex].Cells[colDiasRestantes.Index].Value;
            int dias;
            if (valor != null && int.TryParse(valor.ToString(), out dias) && dias <= 2)
            {
                e.CellStyle.BackColor = Tema.Rosa;
                e.CellStyle.ForeColor = Tema.RojoProfundo;
            }
        }
    }
}
