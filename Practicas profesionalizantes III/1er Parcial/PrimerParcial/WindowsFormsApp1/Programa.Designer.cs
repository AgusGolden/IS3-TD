namespace WindowsFormsApp1
{
    partial class Programa
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDuracion = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCostoBoleto = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.comboboxTipoBoleto = new System.Windows.Forms.ComboBox();
            this.dtpFechaSalida = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaRegreso = new System.Windows.Forms.DateTimePicker();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.AGREGAR = new System.Windows.Forms.GroupBox();
            this.ELIMINAR = new System.Windows.Forms.GroupBox();
            this.FILTRAR = new System.Windows.Forms.GroupBox();
            this.btnVolver = new System.Windows.Forms.Button();
            this.EDITAR = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.AGREGAR.SuspendLayout();
            this.ELIMINAR.SuspendLayout();
            this.FILTRAR.SuspendLayout();
            this.EDITAR.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(217, 23);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Fecha de Salida";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(486, 23);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Duración de Viaje";
            // 
            // txtDuracion
            // 
            this.txtDuracion.Location = new System.Drawing.Point(489, 40);
            this.txtDuracion.Margin = new System.Windows.Forms.Padding(2);
            this.txtDuracion.Name = "txtDuracion";
            this.txtDuracion.Size = new System.Drawing.Size(114, 20);
            this.txtDuracion.TabIndex = 2;
            this.txtDuracion.TextChanged += new System.EventHandler(this.txtDuracion_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(57, 23);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Tipo de Boleto";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(57, 76);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Costo de Boleto";
            // 
            // txtCostoBoleto
            // 
            this.txtCostoBoleto.Location = new System.Drawing.Point(59, 92);
            this.txtCostoBoleto.Margin = new System.Windows.Forms.Padding(2);
            this.txtCostoBoleto.Name = "txtCostoBoleto";
            this.txtCostoBoleto.ReadOnly = true;
            this.txtCostoBoleto.Size = new System.Drawing.Size(130, 20);
            this.txtCostoBoleto.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(217, 76);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Fecha de Regreso";
            // 
            // comboboxTipoBoleto
            // 
            this.comboboxTipoBoleto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboboxTipoBoleto.FormattingEnabled = true;
            this.comboboxTipoBoleto.Location = new System.Drawing.Point(59, 40);
            this.comboboxTipoBoleto.Margin = new System.Windows.Forms.Padding(2);
            this.comboboxTipoBoleto.Name = "comboboxTipoBoleto";
            this.comboboxTipoBoleto.Size = new System.Drawing.Size(130, 21);
            this.comboboxTipoBoleto.TabIndex = 12;
            this.comboboxTipoBoleto.SelectedIndexChanged += new System.EventHandler(this.comboboxTipoBoleto_SelectedIndexChanged);
            // 
            // dtpFechaSalida
            // 
            this.dtpFechaSalida.Location = new System.Drawing.Point(219, 40);
            this.dtpFechaSalida.Margin = new System.Windows.Forms.Padding(2);
            this.dtpFechaSalida.Name = "dtpFechaSalida";
            this.dtpFechaSalida.Size = new System.Drawing.Size(239, 20);
            this.dtpFechaSalida.TabIndex = 13;
            this.dtpFechaSalida.ValueChanged += new System.EventHandler(this.dtpFechaSalida_ValueChanged);
            // 
            // dtpFechaRegreso
            // 
            this.dtpFechaRegreso.Enabled = false;
            this.dtpFechaRegreso.Location = new System.Drawing.Point(219, 91);
            this.dtpFechaRegreso.Margin = new System.Windows.Forms.Padding(2);
            this.dtpFechaRegreso.Name = "dtpFechaRegreso";
            this.dtpFechaRegreso.Size = new System.Drawing.Size(239, 20);
            this.dtpFechaRegreso.TabIndex = 14;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(642, 59);
            this.btnAgregar.Margin = new System.Windows.Forms.Padding(2);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(85, 24);
            this.btnAgregar.TabIndex = 15;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(39, 23);
            this.btnModificar.Margin = new System.Windows.Forms.Padding(2);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(85, 24);
            this.btnModificar.TabIndex = 16;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(38, 23);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(2);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(85, 24);
            this.btnEliminar.TabIndex = 17;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(486, 76);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 13);
            this.label3.TabIndex = 19;
            this.label3.Text = "Numero de Boleto";
            // 
            // txtNumero
            // 
            this.txtNumero.Location = new System.Drawing.Point(489, 92);
            this.txtNumero.Margin = new System.Windows.Forms.Padding(2);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.ReadOnly = true;
            this.txtNumero.Size = new System.Drawing.Size(114, 20);
            this.txtNumero.TabIndex = 18;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(38, 244);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(762, 244);
            this.dataGridView1.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(57, 17);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 13);
            this.label7.TabIndex = 21;
            this.label7.Text = "Buscar Boleto";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(59, 32);
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(130, 20);
            this.txtBuscar.TabIndex = 22;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(237, 25);
            this.btnBuscar.Margin = new System.Windows.Forms.Padding(2);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(85, 24);
            this.btnBuscar.TabIndex = 23;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // AGREGAR
            // 
            this.AGREGAR.Controls.Add(this.btnAgregar);
            this.AGREGAR.Controls.Add(this.label1);
            this.AGREGAR.Controls.Add(this.txtDuracion);
            this.AGREGAR.Controls.Add(this.label2);
            this.AGREGAR.Controls.Add(this.label4);
            this.AGREGAR.Controls.Add(this.txtCostoBoleto);
            this.AGREGAR.Controls.Add(this.label5);
            this.AGREGAR.Controls.Add(this.label6);
            this.AGREGAR.Controls.Add(this.comboboxTipoBoleto);
            this.AGREGAR.Controls.Add(this.dtpFechaSalida);
            this.AGREGAR.Controls.Add(this.label3);
            this.AGREGAR.Controls.Add(this.dtpFechaRegreso);
            this.AGREGAR.Controls.Add(this.txtNumero);
            this.AGREGAR.Location = new System.Drawing.Point(38, 88);
            this.AGREGAR.Margin = new System.Windows.Forms.Padding(2);
            this.AGREGAR.Name = "AGREGAR";
            this.AGREGAR.Padding = new System.Windows.Forms.Padding(2);
            this.AGREGAR.Size = new System.Drawing.Size(762, 129);
            this.AGREGAR.TabIndex = 28;
            this.AGREGAR.TabStop = false;
            this.AGREGAR.Text = "CREATE";
            // 
            // ELIMINAR
            // 
            this.ELIMINAR.Controls.Add(this.btnEliminar);
            this.ELIMINAR.Location = new System.Drawing.Point(642, 8);
            this.ELIMINAR.Margin = new System.Windows.Forms.Padding(2);
            this.ELIMINAR.Name = "ELIMINAR";
            this.ELIMINAR.Padding = new System.Windows.Forms.Padding(2);
            this.ELIMINAR.Size = new System.Drawing.Size(158, 65);
            this.ELIMINAR.TabIndex = 20;
            this.ELIMINAR.TabStop = false;
            this.ELIMINAR.Text = "DELETE";
            // 
            // FILTRAR
            // 
            this.FILTRAR.Controls.Add(this.btnVolver);
            this.FILTRAR.Controls.Add(this.label7);
            this.FILTRAR.Controls.Add(this.txtBuscar);
            this.FILTRAR.Controls.Add(this.btnBuscar);
            this.FILTRAR.Location = new System.Drawing.Point(38, 8);
            this.FILTRAR.Margin = new System.Windows.Forms.Padding(2);
            this.FILTRAR.Name = "FILTRAR";
            this.FILTRAR.Padding = new System.Windows.Forms.Padding(2);
            this.FILTRAR.Size = new System.Drawing.Size(438, 65);
            this.FILTRAR.TabIndex = 18;
            this.FILTRAR.TabStop = false;
            this.FILTRAR.Text = "READ";
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(326, 25);
            this.btnVolver.Margin = new System.Windows.Forms.Padding(2);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(85, 24);
            this.btnVolver.TabIndex = 24;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // EDITAR
            // 
            this.EDITAR.Controls.Add(this.btnModificar);
            this.EDITAR.Location = new System.Drawing.Point(480, 8);
            this.EDITAR.Margin = new System.Windows.Forms.Padding(2);
            this.EDITAR.Name = "EDITAR";
            this.EDITAR.Padding = new System.Windows.Forms.Padding(2);
            this.EDITAR.Size = new System.Drawing.Size(158, 65);
            this.EDITAR.TabIndex = 29;
            this.EDITAR.TabStop = false;
            this.EDITAR.Text = "UPDATE";
            // 
            // Programa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(839, 500);
            this.Controls.Add(this.EDITAR);
            this.Controls.Add(this.ELIMINAR);
            this.Controls.Add(this.FILTRAR);
            this.Controls.Add(this.AGREGAR);
            this.Controls.Add(this.dataGridView1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Programa";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Programa_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.AGREGAR.ResumeLayout(false);
            this.AGREGAR.PerformLayout();
            this.ELIMINAR.ResumeLayout(false);
            this.FILTRAR.ResumeLayout(false);
            this.FILTRAR.PerformLayout();
            this.EDITAR.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDuracion;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCostoBoleto;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboboxTipoBoleto;
        private System.Windows.Forms.DateTimePicker dtpFechaSalida;
        private System.Windows.Forms.DateTimePicker dtpFechaRegreso;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.GroupBox AGREGAR;
        private System.Windows.Forms.GroupBox ELIMINAR;
        private System.Windows.Forms.GroupBox FILTRAR;
        private System.Windows.Forms.GroupBox EDITAR;
        private System.Windows.Forms.Button btnVolver;
    }
}

