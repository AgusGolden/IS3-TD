namespace UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.Button btnCrearPedido;
        private System.Windows.Forms.Button btnIniciarProduccion;
        private System.Windows.Forms.Button btnDeshacer;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnExportJson;
        private System.Windows.Forms.Button btnCalcularCosto;
        private System.Windows.Forms.DataGridView dgvPedidos;
        private System.Windows.Forms.Timer timer1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.btnCrearPedido = new System.Windows.Forms.Button();
            this.btnIniciarProduccion = new System.Windows.Forms.Button();
            this.btnDeshacer = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnExportJson = new System.Windows.Forms.Button();
            this.btnCalcularCosto = new System.Windows.Forms.Button();
            this.dgvPedidos = new System.Windows.Forms.DataGridView();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).BeginInit();
            this.SuspendLayout();
            // 
            // txtCliente
            // 
            this.txtCliente.Location = new System.Drawing.Point(12, 12);
            this.txtCliente.Size = new System.Drawing.Size(200, 23);
            // 
            // btnCrearPedido
            // 
            this.btnCrearPedido.Location = new System.Drawing.Point(220, 12);
            this.btnCrearPedido.Size = new System.Drawing.Size(120, 23);
            this.btnCrearPedido.Text = "Crear Pedido";
            this.btnCrearPedido.Click += new System.EventHandler(this.btnCrearPedido_Click);
            // 
            // btnIniciarProduccion
            // 
            this.btnIniciarProduccion.Location = new System.Drawing.Point(350, 12);
            this.btnIniciarProduccion.Size = new System.Drawing.Size(150, 23);
            this.btnIniciarProduccion.Text = "Iniciar Producción";
            this.btnIniciarProduccion.Click += new System.EventHandler(this.btnIniciarProduccion_Click);
            // 
            // btnDeshacer
            // 
            this.btnDeshacer.Location = new System.Drawing.Point(510, 12);
            this.btnDeshacer.Size = new System.Drawing.Size(100, 23);
            this.btnDeshacer.Text = "Deshacer";
            this.btnDeshacer.Click += new System.EventHandler(this.btnDeshacer_Click);
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Location = new System.Drawing.Point(12, 350);
            this.btnExportCsv.Size = new System.Drawing.Size(120, 23);
            this.btnExportCsv.Text = "Exportar CSV";
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // btnExportJson
            // 
            this.btnExportJson.Location = new System.Drawing.Point(140, 350);
            this.btnExportJson.Size = new System.Drawing.Size(120, 23);
            this.btnExportJson.Text = "Exportar JSON";
            this.btnExportJson.Click += new System.EventHandler(this.btnExportJson_Click);
            // 
            // btnCalcularCosto
            // 
            this.btnCalcularCosto.Location = new System.Drawing.Point(270, 350);
            this.btnCalcularCosto.Size = new System.Drawing.Size(150, 23);
            this.btnCalcularCosto.Text = "Calcular Costo";
            this.btnCalcularCosto.Click += new System.EventHandler(this.btnCalcularCosto_Click);
            // 
            // dgvPedidos
            // 
            this.dgvPedidos.Location = new System.Drawing.Point(12, 50);
            this.dgvPedidos.Size = new System.Drawing.Size(760, 290);
            this.dgvPedidos.ReadOnly = true;
            this.dgvPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            this.timer1.Enabled = true;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(784, 381);
            this.Controls.Add(this.txtCliente);
            this.Controls.Add(this.btnCrearPedido);
            this.Controls.Add(this.btnIniciarProduccion);
            this.Controls.Add(this.btnDeshacer);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.btnExportJson);
            this.Controls.Add(this.btnCalcularCosto);
            this.Controls.Add(this.dgvPedidos);
            this.Text = "Sistema de Producción - Patrones de Diseño";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
