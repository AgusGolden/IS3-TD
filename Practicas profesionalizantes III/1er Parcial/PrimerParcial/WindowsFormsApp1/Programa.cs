using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Logic;
using Domain;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;

namespace WindowsFormsApp1
{
    public partial class Programa : Form
    {
        private bool isEditing = false;

        public Programa()
        {
            InitializeComponent();

            // Obtener la cadena de conexión del archivo de configuración
            var connectionString = ConfigurationManager.ConnectionStrings["SqlServerConnectionString"].ConnectionString;

            // tipos de boletos definidos
            comboboxTipoBoleto.Items.AddRange(Enum.GetNames(typeof(TipoBoletoEnum)));
            comboboxTipoBoleto.SelectedIndex = 0;

            // calcula y muestra el numero de boleto autocompletado
            NumeroBoleto();

            btnVolver.Enabled = false;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            AgregarBoleto();
        }

        public void AgregarBoleto()
        {
            try
            {
                // Validar que se ha seleccionado un tipo de boleto
                if (comboboxTipoBoleto.SelectedItem == null || 
                    comboboxTipoBoleto.SelectedItem.ToString() == "Todos")
                {
                    MessageBox.Show("Por favor, seleccione un tipo de boleto válido.");
                    return;
                }

                DateTime fechaSalida;
                // Validar que la fecha de salida sea válida
                if (!DateTime.TryParse(dtpFechaSalida.Text, out fechaSalida))
                {
                    MessageBox.Show("Por favor, ingrese una fecha de salida válida.");
                    return;
                }

                int tiempoEnDias = int.Parse(txtDuracion.Text);
                // Validar que el tiempo en días sea un número entero válido
                if (!int.TryParse(txtDuracion.Text, out tiempoEnDias) || tiempoEnDias <= 0)
                {
                    MessageBox.Show("Por favor, ingrese una duración válida en días (un número entero mayor que cero).");
                    return;
                }

                // Obtener el nuevo número de boleto
                BoletoLogic boletoLogic = new BoletoLogic();
                int nuevo_numero = boletoLogic.ObtenerNuevoNumeroBoleto();
                //NumeroBoleto();

                string tipoBoleto = comboboxTipoBoleto.SelectedItem.ToString();
                Boleto nuevoBoleto;
                TipoBoletoEnum tipo;

                if (tipoBoleto == "Turista")
                {
                    nuevoBoleto = new Turista(nuevo_numero, fechaSalida, tiempoEnDias);
                    tipo = TipoBoletoEnum.Turista;
                }
                else if (tipoBoleto == "Ejecutivo")
                {
                    nuevoBoleto = new Ejecutivo(nuevo_numero, fechaSalida, tiempoEnDias);
                    tipo = TipoBoletoEnum.Ejecutivo;
                }
                else
                {
                    MessageBox.Show("Tipo de boleto no válido.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show("¿Deseas agregar un nuevo boleto?", "Mensaje", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (respuesta == DialogResult.Yes)
                {
                    // Agregar el boleto mediante BLL
                    boletoLogic.Agregar(nuevoBoleto, tipo);
                    MessageBox.Show($"El boleto Nº{nuevo_numero} fue agregado exitosamente.");
                    NumeroBoleto();
                    ListarTodos();
                }
                else if (respuesta == DialogResult.No)
                {
                    MessageBox.Show("No se agregó el boleto");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Se produjo un error al agregar el boleto: {ex.GetType().Name} - {ex.Message}");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            ModificarBoletos();
        }

        public void ModificarBoletos()
        {
            try
            {
                if (!isEditing)
                {
                    // desactivar solo lectura
                    dataGridView1.ReadOnly = false;

                    foreach (DataGridViewColumn column in dataGridView1.Columns)
                    {
                        // Permitir edición en todas las columnas
                        column.ReadOnly = false; 
                    }
                    btnModificar.Text = "Confirmar";
                    isEditing = true;
                }
                else
                {
                    DialogResult respuesta = MessageBox.Show("¿Deseas guardar las modificaciones?", "Mensaje",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (respuesta == DialogResult.Yes)
                    {
                        try
                        {
                            foreach (DataGridViewRow dataGridViewRow in dataGridView1.Rows)
                            {
                                object[] fila = new object[]
                                {
                                Convert.ToInt32(dataGridViewRow.Cells["ID"].Value),
                                Convert.ToInt32(dataGridViewRow.Cells["Numero"].Value),
                                Convert.ToDateTime(dataGridViewRow.Cells["Fecha de Salida"].Value),
                                Convert.ToInt32(dataGridViewRow.Cells["Duración"].Value),
                                Convert.ToString(dataGridViewRow.Cells["Tipo de Boleto"].Value),
                                Convert.ToDecimal(dataGridViewRow.Cells["Embarque"].Value),
                                Convert.ToDecimal(dataGridViewRow.Cells["Incremento"].Value),
                                Convert.ToDecimal(dataGridViewRow.Cells["Total"].Value),
                                Convert.ToDateTime(dataGridViewRow.Cells["Fecha de Venta"].Value)
                                };

                                // Agregar el boleto mediante BLL
                                BoletoLogic boletoLogic = new BoletoLogic();
                                boletoLogic.Actualizar(fila);
                            }
                            MessageBox.Show("El boleto fue actualizado exitosamente.");
                            ListarTodos();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Se produjo un error al modificar los boletos: {ex.GetType().Name} - {ex.Message}");
                        }
                        finally
                        {
                            dataGridView1.ReadOnly = true;
                            foreach (DataGridViewColumn column in dataGridView1.Columns)
                            {
                                // Desactivar nuevamente la edición en todas las columnas
                                column.ReadOnly = true;
                            }
                            btnModificar.Text = "Modificar";
                            isEditing = false;
                        }
                    }
                    else if (respuesta == DialogResult.No)
                    {
                        MessageBox.Show("Se descartaron las modificaciones");
                        ListarTodos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar los boletos: {ex.Message}");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarBoletos();
        }

        public void EliminarBoletos()
        {
            try
            {
                BoletoLogic boletoLogic = new BoletoLogic();

                // Verificar si se han seleccionado filas para eliminar
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    DialogResult respuesta = MessageBox.Show("¿Estás seguro de que deseas eliminar los boletos seleccionados?", "Confirmar Eliminación",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (respuesta == DialogResult.Yes)
                    {
                        foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                        {
                            object[] fila = new object[]
                            {
                                Convert.ToInt32(row.Cells["ID"].Value),
                                Convert.ToInt32(row.Cells["Numero"].Value),
                                Convert.ToDateTime(row.Cells["Fecha de Salida"].Value),
                                Convert.ToInt32(row.Cells["Duración"].Value),
                                Convert.ToString(row.Cells["Tipo de Boleto"].Value),
                                Convert.ToDecimal(row.Cells["Embarque"].Value),
                                Convert.ToDecimal(row.Cells["Incremento"].Value),
                                Convert.ToDecimal(row.Cells["Total"].Value),
                                Convert.ToDateTime(row.Cells["Fecha de Venta"].Value),
                            };

                            // Llamar al método de la capa lógica para eliminar fila
                            boletoLogic.Eliminar(fila);
                        }

                        // Actualizar la vista después de eliminar los boletos
                        ListarTodos();
                        MessageBox.Show("Las filas seleccionadas fueron eliminadas exitosamente.", "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, seleccione al menos una fila para eliminar.", "Sin Selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Se produjo un error al eliminar los boletos: {ex.GetType().Name} - {ex.Message}", "Error de Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                BoletoLogic boletoLogic = new BoletoLogic();

                if (int.TryParse(txtBuscar.Text, out int numero))
                {
                    DataTable resultado = boletoLogic.Buscar(numero);

                    if (resultado.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = resultado;
                        btnVolver.Enabled = true;  // habilitar botón
                    }
                    else
                    {
                        MessageBox.Show("Boleto no encontrado.", "Resultado de Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la busqueda del boleto: {ex.Message}");
            }
        }

        private void CalcularFechaRegreso()
        {
            if (DateTime.TryParse(dtpFechaSalida.Text, out DateTime fechaSalida) &&
                int.TryParse(txtDuracion.Text, out int duracion))
            {
                DateTime fechaRegreso = fechaSalida.AddDays(duracion);
                dtpFechaRegreso.Value = fechaRegreso;
            }
        }

        private void CalcularCostoBoleto()
        {
            if (comboboxTipoBoleto.SelectedItem != null)
            {
                string tipoBoleto = comboboxTipoBoleto.SelectedItem.ToString();
                double costoBoleto;
                int tiempoEnDias;
                try
                {
                    tiempoEnDias = Convert.ToInt32(txtDuracion.Text);
                }
                catch
                {
                    tiempoEnDias = 0;
                }
                

                if (tipoBoleto == "Turista")
                {
                    DateTime fechaSalida = dtpFechaSalida.Value;
                    Turista turista = new Turista(0, fechaSalida, tiempoEnDias);
                    costoBoleto = turista.CostoBoleto();
                }
                else if (tipoBoleto == "Ejecutivo")
                {
                    DateTime fechaSalida = dtpFechaSalida.Value;
                    Ejecutivo ejecutivo = new Ejecutivo(0, fechaSalida, tiempoEnDias);
                    costoBoleto = ejecutivo.CostoBoleto();
                }
                else
                {
                    MessageBox.Show("Tipo de boleto no válido.");
                    return;
                }
                txtCostoBoleto.Text = costoBoleto.ToString("C");
            }
        }

        private void dtpFechaSalida_ValueChanged(object sender, EventArgs e)
        {
            CalcularFechaRegreso();
        }

        private void txtDuracion_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDuracion.Text))
            {
                if (int.TryParse(txtDuracion.Text, out int tiempoEnDias))
                {
                    if (tiempoEnDias > 0 && tiempoEnDias <= 1000)
                    {
                        CalcularFechaRegreso();
                        //CalcularCostoBoleto();
                    }
                    else
                    {
                        // Mostrar un mensaje de error si la duración está fuera del rango válido
                        MessageBox.Show("Por favor, ingrese una duración válida en días (1 <= X <= 1000).");
                        // Vaciar el TextBox si la entrada no es válida
                        txtDuracion.Text = ""; 
                    }
                }
                else
                {
                    // Mostrar un mensaje de error si la entrada no es un número válido
                    MessageBox.Show("Por favor, ingrese un número válido para la duración del viaje.");
                    // Vaciar el TextBox si la entrada no es válida
                    txtDuracion.Text = ""; 
                }
            }
        }
        
        public void NumeroBoleto()
        {
            BoletoLogic boletoLogic = new BoletoLogic();
            int nuevo_numero = boletoLogic.ObtenerNuevoNumeroBoleto();
            txtNumero.Text = nuevo_numero.ToString();
        }

        private void comboboxTipoBoleto_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (comboboxTipoBoleto.SelectedItem.ToString() == "Todos")
            {
                // Limpiar el TextBox del precio del boleto
                txtCostoBoleto.Clear();
            }
            else
            {
                // Calcular y mostrar el costo del boleto
                CalcularCostoBoleto();
            }
        }

        private void Programa_Load(object sender, EventArgs e)
        {
            ListarTodos();
        }

        public void ListarTodos()
        {
            BoletoLogic boletoLogic = new BoletoLogic();
            dataGridView1.DataSource = boletoLogic.ListarTodos();
            Volver();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            ListarTodos();
        }

        public void Volver()
        {
            btnVolver.Enabled = false;
            txtBuscar.Clear();
        }
    }
}