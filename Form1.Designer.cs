namespace HotelReservas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNombre = new TextBox();
            txtHabitacion = new TextBox();
            txtDocumento = new TextBox();
            txtTarifa = new TextBox();
            txtNoches = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cbTipoHabitacion = new ComboBox();
            label6 = new Label();
            dtpFechaReserva = new DateTimePicker();
            label7 = new Label();
            btnAgregar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvReservas = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colDocumento = new DataGridViewTextBoxColumn();
            colHabitacion = new DataGridViewTextBoxColumn();
            colTipo = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colNoches = new DataGridViewTextBoxColumn();
            colTarifa = new DataGridViewTextBoxColumn();
            colCosto = new DataGridViewTextBoxColumn();
            txtObservaciones = new TextBox();
            label8 = new Label();
            label9 = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnMostrarTodo = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(132, 27);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 0;
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(132, 99);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(125, 27);
            txtHabitacion.TabIndex = 1;
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(132, 60);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(125, 27);
            txtDocumento.TabIndex = 2;
            // 
            // txtTarifa
            // 
            txtTarifa.Location = new Point(132, 179);
            txtTarifa.Name = "txtTarifa";
            txtTarifa.Size = new Size(125, 27);
            txtTarifa.TabIndex = 3;
            // 
            // txtNoches
            // 
            txtNoches.Location = new Point(132, 138);
            txtNoches.Name = "txtNoches";
            txtNoches.Size = new Size(125, 27);
            txtNoches.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 30);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 5;
            label1.Text = "Nombre Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 63);
            label2.Name = "label2";
            label2.Size = new Size(87, 20);
            label2.TabIndex = 6;
            label2.Text = "Documento";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 102);
            label3.Name = "label3";
            label3.Size = new Size(103, 20);
            label3.TabIndex = 7;
            label3.Text = "Nº Habitación";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(57, 141);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 8;
            label4.Text = "Noches";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(70, 182);
            label5.Name = "label5";
            label5.Size = new Size(45, 20);
            label5.TabIndex = 9;
            label5.Text = "Tarifa";
            // 
            // cbTipoHabitacion
            // 
            cbTipoHabitacion.FormattingEnabled = true;
            cbTipoHabitacion.Location = new Point(432, 22);
            cbTipoHabitacion.Name = "cbTipoHabitacion";
            cbTipoHabitacion.Size = new Size(151, 28);
            cbTipoHabitacion.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(310, 27);
            label6.Name = "label6";
            label6.Size = new Size(116, 20);
            label6.TabIndex = 11;
            label6.Text = "Tipo Habitación";
            // 
            // dtpFechaReserva
            // 
            dtpFechaReserva.Location = new Point(432, 68);
            dtpFechaReserva.Name = "dtpFechaReserva";
            dtpFechaReserva.Size = new Size(151, 27);
            dtpFechaReserva.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(379, 73);
            label7.Name = "label7";
            label7.Size = new Size(47, 20);
            label7.TabIndex = 13;
            label7.Text = "Fecha";
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(109, 388);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(82, 33);
            btnAgregar.TabIndex = 14;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(197, 388);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(78, 33);
            btnEditar.TabIndex = 15;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(515, 388);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(81, 33);
            btnEliminar.TabIndex = 16;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(611, 388);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(83, 33);
            btnLimpiar.TabIndex = 17;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvReservas
            // 
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Columns.AddRange(new DataGridViewColumn[] { colNombre, colDocumento, colHabitacion, colTipo, colFecha, colNoches, colTarifa, colCosto });
            dgvReservas.Location = new Point(12, 216);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.RowHeadersWidth = 51;
            dgvReservas.Size = new Size(776, 166);
            dgvReservas.TabIndex = 18;
            dgvReservas.CellClick += dgvReservas_CellClick;
            // 
            // colNombre
            // 
            colNombre.HeaderText = "Cliente";
            colNombre.MinimumWidth = 6;
            colNombre.Name = "colNombre";
            colNombre.Width = 125;
            // 
            // colDocumento
            // 
            colDocumento.HeaderText = "Documento";
            colDocumento.MinimumWidth = 6;
            colDocumento.Name = "colDocumento";
            colDocumento.Width = 125;
            // 
            // colHabitacion
            // 
            colHabitacion.HeaderText = "Habitación";
            colHabitacion.MinimumWidth = 6;
            colHabitacion.Name = "colHabitacion";
            colHabitacion.Width = 125;
            // 
            // colTipo
            // 
            colTipo.HeaderText = "Tipo";
            colTipo.MinimumWidth = 6;
            colTipo.Name = "colTipo";
            colTipo.Width = 125;
            // 
            // colFecha
            // 
            colFecha.HeaderText = "Fecha";
            colFecha.MinimumWidth = 6;
            colFecha.Name = "colFecha";
            colFecha.Width = 125;
            // 
            // colNoches
            // 
            colNoches.HeaderText = "Noches";
            colNoches.MinimumWidth = 6;
            colNoches.Name = "colNoches";
            colNoches.Width = 125;
            // 
            // colTarifa
            // 
            colTarifa.HeaderText = "Tarifa";
            colTarifa.MinimumWidth = 6;
            colTarifa.Name = "colTarifa";
            colTarifa.Width = 125;
            // 
            // colCosto
            // 
            colCosto.HeaderText = "Costo Total";
            colCosto.MinimumWidth = 6;
            colCosto.Name = "colCosto";
            colCosto.Width = 125;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(432, 112);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(250, 34);
            txtObservaciones.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(321, 115);
            label8.Name = "label8";
            label8.Size = new Size(105, 20);
            label8.TabIndex = 20;
            label8.Text = "Observaciones";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(327, 160);
            label9.Name = "label9";
            label9.Size = new Size(100, 20);
            label9.TabIndex = 21;
            label9.Text = "Buscar cliente";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(432, 157);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(125, 27);
            txtBuscar.TabIndex = 22;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(281, 388);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(83, 33);
            btnBuscar.TabIndex = 23;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnMostrarTodo
            // 
            btnMostrarTodo.Location = new Point(379, 388);
            btnMostrarTodo.Name = "btnMostrarTodo";
            btnMostrarTodo.Size = new Size(130, 33);
            btnMostrarTodo.TabIndex = 24;
            btnMostrarTodo.Text = "Mostrar Todo";
            btnMostrarTodo.UseVisualStyleBackColor = true;
            btnMostrarTodo.Click += btnMostrarTodo_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnMostrarTodo);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(txtObservaciones);
            Controls.Add(dgvReservas);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnAgregar);
            Controls.Add(label7);
            Controls.Add(dtpFechaReserva);
            Controls.Add(label6);
            Controls.Add(cbTipoHabitacion);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNoches);
            Controls.Add(txtTarifa);
            Controls.Add(txtDocumento);
            Controls.Add(txtHabitacion);
            Controls.Add(txtNombre);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtHabitacion;
        private TextBox txtDocumento;
        private TextBox txtTarifa;
        private TextBox txtNoches;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cbTipoHabitacion;
        private Label label6;
        private DateTimePicker dtpFechaReserva;
        private Label label7;
        private Button btnAgregar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private DataGridView dgvReservas;
        private TextBox txtObservaciones;
        private Label label8;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colDocumento;
        private DataGridViewTextBoxColumn colHabitacion;
        private DataGridViewTextBoxColumn colTipo;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colNoches;
        private DataGridViewTextBoxColumn colTarifa;
        private DataGridViewTextBoxColumn colCosto;
        private Label label9;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Button btnMostrarTodo;
    }
}
