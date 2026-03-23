using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HotelReservas
{
    public partial class Form1 : Form
    {
        private List<Reserva> reservas = new List<Reserva>();
        private int indiceSeleccionado = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbTipoHabitacion.Items.Clear();
            cbTipoHabitacion.Items.Add("Estándar");
            cbTipoHabitacion.Items.Add("VIP");
            cbTipoHabitacion.SelectedIndex = 0;

            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.MultiSelect = false;
            dgvReservas.ReadOnly = true;
            dgvReservas.AllowUserToAddRows = false;

            ActualizarGrid();
        }

        private void ActualizarGrid()
        {
            MostrarReservas(reservas);
        }

        private void MostrarReservas(List<Reserva> lista)
        {
            dgvReservas.Rows.Clear();

            foreach (var r in lista)
            {
                dgvReservas.Rows.Add(
                    r.NombreCliente,
                    r.DocumentoCliente,
                    r.NumeroHabitacion,
                    r.TipoHabitacion,
                    r.FechaReserva.ToShortDateString(),
                    r.DuracionEstadia,
                    r.TarifaPorNoche,
                    r.CalcularCostoTotal()
                );
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDocumento.Clear();
            txtHabitacion.Clear();
            txtNoches.Clear();
            txtTarifa.Clear();
            txtObservaciones.Clear();
            txtBuscar.Clear();

            cbTipoHabitacion.SelectedIndex = 0;
            dtpFechaReserva.Value = DateTime.Now;

            indiceSeleccionado = -1;
        }

        private bool ValidarCamposObligatorios()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del cliente es obligatorio.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHabitacion.Text))
            {
                MessageBox.Show("El número de habitación es obligatorio.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNoches.Text))
            {
                MessageBox.Show("La duración de la estadía es obligatoria.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTarifa.Text))
            {
                MessageBox.Show("La tarifa por noche es obligatoria.");
                return false;
            }

            return true;
        }

        private bool HayConflictoReserva(int numeroHabitacion, DateTime fechaIngreso, int noches, int indiceIgnorar = -1)
        {
            DateTime nuevaSalida = fechaIngreso.AddDays(noches);

            for (int i = 0; i < reservas.Count; i++)
            {
                if (i == indiceIgnorar)
                    continue;

                Reserva existente = reservas[i];

                if (existente.NumeroHabitacion == numeroHabitacion)
                {
                    DateTime inicioExistente = existente.FechaReserva;
                    DateTime finExistente = existente.FechaSalida();

                    bool seCruzan = fechaIngreso < finExistente && nuevaSalida > inicioExistente;

                    if (seCruzan)
                        return true;
                }
            }

            return false;
        }

        private Reserva CrearReservaDesdeFormulario()
        {
            string nombre = txtNombre.Text.Trim();
            string documento = txtDocumento.Text.Trim();
            string tipo = cbTipoHabitacion.Text;
            string observaciones = txtObservaciones.Text.Trim();

            int numeroHabitacion = int.Parse(txtHabitacion.Text);
            int noches = int.Parse(txtNoches.Text);
            decimal tarifa = decimal.Parse(txtTarifa.Text);
            DateTime fecha = dtpFechaReserva.Value.Date;

            if (noches <= 1)
                throw new Exception("La duración de la estadía debe ser mayor a 1 noche.");

            if (tarifa <= 0)
                throw new Exception("La tarifa debe ser mayor que cero.");

            if (tipo != "Estándar" && tipo != "VIP")
                throw new Exception("El tipo de habitación no es válido.");

            if (tipo == "VIP")
            {
                return new HabitacionVIP(nombre, documento, numeroHabitacion, fecha, noches, tarifa, observaciones);
            }

            return new HabitacionEstandar(nombre, documento, numeroHabitacion, fecha, noches, tarifa, observaciones);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCamposObligatorios())
                    return;

                Reserva nuevaReserva = CrearReservaDesdeFormulario();

                if (HayConflictoReserva(nuevaReserva.NumeroHabitacion, nuevaReserva.FechaReserva, nuevaReserva.DuracionEstadia))
                {
                    MessageBox.Show("Ya existe una reserva para esa habitación en ese rango de fechas.");
                    return;
                }

                reservas.Add(nuevaReserva);
                ActualizarGrid();
                LimpiarCampos();

                MessageBox.Show("Reserva registrada correctamente.");
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifique que habitación, noches y tarifa tengan valores numéricos válidos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvReservas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.RowIndex < reservas.Count)
                {
                    indiceSeleccionado = e.RowIndex;
                    Reserva reserva = reservas[indiceSeleccionado];

                    txtNombre.Text = reserva.NombreCliente;
                    txtDocumento.Text = reserva.DocumentoCliente;
                    txtHabitacion.Text = reserva.NumeroHabitacion.ToString();
                    txtNoches.Text = reserva.DuracionEstadia.ToString();
                    txtTarifa.Text = reserva.TarifaPorNoche.ToString();
                    txtObservaciones.Text = reserva.Observaciones;
                    cbTipoHabitacion.Text = reserva.TipoHabitacion;
                    dtpFechaReserva.Value = reserva.FechaReserva;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar la reserva: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (indiceSeleccionado < 0 || indiceSeleccionado >= reservas.Count)
                {
                    MessageBox.Show("Debe seleccionar una reserva para editar.");
                    return;
                }

                if (!ValidarCamposObligatorios())
                    return;

                Reserva reservaEditada = CrearReservaDesdeFormulario();

                if (HayConflictoReserva(
                    reservaEditada.NumeroHabitacion,
                    reservaEditada.FechaReserva,
                    reservaEditada.DuracionEstadia,
                    indiceSeleccionado))
                {
                    MessageBox.Show("Existe conflicto con otra reserva para esa habitación en esas fechas.");
                    return;
                }

                reservas[indiceSeleccionado] = reservaEditada;
                ActualizarGrid();
                LimpiarCampos();

                MessageBox.Show("Reserva editada correctamente.");
            }
            catch (FormatException)
            {
                MessageBox.Show("Revise los campos numéricos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (indiceSeleccionado < 0 || indiceSeleccionado >= reservas.Count)
                {
                    MessageBox.Show("Debe seleccionar una reserva para eliminar.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Desea eliminar esta reserva?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (respuesta == DialogResult.Yes)
                {
                    reservas.RemoveAt(indiceSeleccionado);
                    ActualizarGrid();
                    LimpiarCampos();

                    MessageBox.Show("Reserva eliminada correctamente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            ActualizarGrid();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string textoBusqueda = txtBuscar.Text.Trim().ToLower();

                if (string.IsNullOrWhiteSpace(textoBusqueda))
                {
                    MessageBox.Show("Ingrese un nombre para buscar.");
                    return;
                }

                List<Reserva> resultados = reservas
                    .Where(r => r.NombreCliente.ToLower().Contains(textoBusqueda))
                    .ToList();

                if (resultados.Count == 0)
                {
                    MessageBox.Show("No se encontraron reservas con ese nombre.");
                }

                MostrarReservas(resultados);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        private void btnMostrarTodo_Click(object sender, EventArgs e)
        {
            ActualizarGrid();
            txtBuscar.Clear();
        }
    }
}