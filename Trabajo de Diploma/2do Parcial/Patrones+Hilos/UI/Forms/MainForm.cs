using DOMAIN.ChainOfResponsibility;
using DOMAIN.Entities;
using DOMAIN.Observer;
using DOMAIN.Strategy;
using SERVICES.Adapter;
using SERVICES.Command;
using SERVICES.Decorators;
using SERVICES.Implementations;
using SERVICES.Interfaces;
using System;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class MainForm : Form, IObserverPedido
    {
        private readonly IPedidoService _pedidoService;
        private readonly CommandInvoker _invoker;
        private ValidadorPedido _validadorCadena;

        public MainForm()
        {
            InitializeComponent();

            _pedidoService = new PedidoServiceLogger(PedidoService.Instancia);
            _invoker = new CommandInvoker();

            ConstruirCadenaValidacion();
            RefrescarGrilla();
        }

        private void ConstruirCadenaValidacion()
        {
            var v1 = new ValidarClienteVacio();
            var v2 = new ValidarClienteSoloLetras();
            v1.SetSiguiente(v2);
            _validadorCadena = v1;
        }

        private void btnCrearPedido_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCliente.Text))
            {
                MessageBox.Show("Ingrese un cliente válido.");
                return;
            }

            var pedido = new Pedido { Cliente = txtCliente.Text };
            try
            {
                _validadorCadena.Procesar(pedido);

                var cmd = new CrearPedidoCommand(_pedidoService, txtCliente.Text);
                _invoker.Ejecutar(cmd);

                foreach (var p in _pedidoService.ListarPedidos())
                    p.Suscribir(this);

                RefrescarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnIniciarProduccion_Click(object sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow == null) return;

            var id = (Guid)dgvPedidos.CurrentRow.Cells["Id"].Value;
            var cmd = new IniciarProduccionCommand(_pedidoService, id);
            _invoker.Ejecutar(cmd);
        }

        private void btnCancelarProduccion_Click(object sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow == null) return;
            var id = (Guid)dgvPedidos.CurrentRow.Cells["Id"].Value;
            _pedidoService.CancelarProduccion(id);
        }

        private void btnDeshacer_Click(object sender, EventArgs e)
        {
            _invoker.DeshacerUltimo();
            RefrescarGrilla();
        }

        private void btnExportJson_Click(object sender, EventArgs e)
        {
            _pedidoService.ExportarPedidos(new ExportadorJSON(), "pedidos.json");
            MessageBox.Show("Exportado como JSON.");
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            _pedidoService.ExportarPedidos(new ExportadorCSV(), "pedidos.csv");
            MessageBox.Show("Exportado como CSV.");
        }

        private void btnCalcularCosto_Click(object sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow == null) return;
            var id = (Guid)dgvPedidos.CurrentRow.Cells["Id"].Value;

            var strategy = new CostoPorTiempoProduccion();
            double costo = _pedidoService.CalcularCosto(id, strategy);

            MessageBox.Show($"Costo del pedido: {costo.ToString("0.00")} $");
        }

        private void btnTemplate_Click(object sender, EventArgs e)
        {
            if (dgvPedidos.CurrentRow == null) return;
            var id = (Guid)dgvPedidos.CurrentRow.Cells["Id"].Value;
            _pedidoService.EjecutarProcesoTemplate(id);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            RefrescarGrilla();
        }

        private void RefrescarGrilla()
        {
            dgvPedidos.DataSource = _pedidoService.ListarPedidos()
                .Select(p => new
                {
                    p.Id,
                    p.Cliente,
                    Estado = p.Estado.GetType().Name.Replace("Estado", ""),
                    Progreso = $"{p.Progreso} %"
                }).ToList();
        }

        public void Actualizar(Pedido pedido)
        {
            if (InvokeRequired)
                Invoke(new Action(RefrescarGrilla));
            else
                RefrescarGrilla();
        }
    }
}
