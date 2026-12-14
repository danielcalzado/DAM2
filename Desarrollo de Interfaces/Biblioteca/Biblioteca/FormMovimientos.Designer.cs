namespace Biblioteca
{
    partial class FormMovimientos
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
            lblBuscar = new Label();
            cmbCampo = new ComboBox();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            listView1 = new ListView();
            lblTotal = new Label();
            btnTodos = new Button();
            lblTituloModificar = new Label();
            lblModFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblModUsuario = new Label();
            cmbUsuario = new ComboBox();
            lblModLimite = new Label();
            dtpFechaLimite = new DateTimePicker();
            btnModificar = new Button();
            btnAyuda = new Button();
            colFecha = new ColumnHeader();
            colTipo = new ColumnHeader();
            colUsuario = new ColumnHeader();
            colDepartamento = new ColumnHeader();
            colLibro = new ColumnHeader();
            colFechaLimite = new ColumnHeader();
            helpProvider1 = new HelpProvider();
            SuspendLayout();
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(20, 23);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(82, 15);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar por:";
            // 
            // cmbCampo
            // 
            cmbCampo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCampo.FormattingEnabled = true;
            cmbCampo.Location = new Point(100, 20);
            helpProvider1.SetHelpString(cmbCampo, "Campo por el que se busca: título, usuario, fecha, tipo o departamento.");
            cmbCampo.Name = "cmbCampo";
            cmbCampo.Size = new Size(130, 23);
            cmbCampo.TabIndex = 1;
            helpProvider1.SetShowHelp(cmbCampo, true);
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(240, 20);
            helpProvider1.SetHelpString(txtBuscar, "Texto a buscar. Las fechas se escriben d/m/aaaa y el tipo prestamo o devolucion.");
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(200, 23);
            txtBuscar.TabIndex = 2;
            helpProvider1.SetShowHelp(txtBuscar, true);
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(450, 18);
            helpProvider1.SetHelpString(btnBuscar, "Muestra solo los movimientos que cumplen la búsqueda.");
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(90, 30);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnBuscar, true);
            btnBuscar.Click += btnBuscar_Click;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { colFecha, colTipo, colUsuario, colDepartamento, colLibro, colFechaLimite });
            listView1.FullRowSelect = true;
            listView1.Location = new Point(20, 60);
            listView1.MultiSelect = false;
            helpProvider1.SetHelpString(listView1, "Historial de préstamos y devoluciones. Selecciona uno para modificarlo.");
            listView1.Name = "listView1";
            listView1.Size = new Size(840, 280);
            listView1.TabIndex = 4;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            helpProvider1.SetShowHelp(listView1, true);
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(20, 345);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(5, 15);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "";
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(550, 18);
            helpProvider1.SetHelpString(btnTodos, "Vuelve a mostrar todos los movimientos.");
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(90, 30);
            btnTodos.TabIndex = 6;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnTodos, true);
            btnTodos.Click += btnTodos_Click;
            // 
            // lblTituloModificar
            // 
            lblTituloModificar.AutoSize = true;
            lblTituloModificar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloModificar.Location = new Point(20, 375);
            lblTituloModificar.Name = "lblTituloModificar";
            lblTituloModificar.Size = new Size(145, 15);
            lblTituloModificar.TabIndex = 7;
            lblTituloModificar.Text = "Modificar movimiento";
            // 
            // lblModFecha
            // 
            lblModFecha.AutoSize = true;
            lblModFecha.Location = new Point(20, 408);
            lblModFecha.Name = "lblModFecha";
            lblModFecha.Size = new Size(47, 15);
            lblModFecha.TabIndex = 8;
            lblModFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(70, 405);
            helpProvider1.SetHelpString(dtpFecha, "Fecha en que ocurrió el movimiento.");
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(120, 23);
            dtpFecha.TabIndex = 9;
            helpProvider1.SetShowHelp(dtpFecha, true);
            // 
            // lblModUsuario
            // 
            lblModUsuario.AutoSize = true;
            lblModUsuario.Location = new Point(210, 408);
            lblModUsuario.Name = "lblModUsuario";
            lblModUsuario.Size = new Size(61, 15);
            lblModUsuario.TabIndex = 10;
            lblModUsuario.Text = "Usuario:";
            // 
            // cmbUsuario
            // 
            cmbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsuario.FormattingEnabled = true;
            cmbUsuario.Location = new Point(270, 405);
            helpProvider1.SetHelpString(cmbUsuario, "Usuario del préstamo (en las devoluciones no se puede cambiar).");
            cmbUsuario.Name = "cmbUsuario";
            cmbUsuario.Size = new Size(230, 23);
            cmbUsuario.TabIndex = 11;
            helpProvider1.SetShowHelp(cmbUsuario, true);
            // 
            // lblModLimite
            // 
            lblModLimite.AutoSize = true;
            lblModLimite.Location = new Point(520, 408);
            lblModLimite.Name = "lblModLimite";
            lblModLimite.Size = new Size(96, 15);
            lblModLimite.TabIndex = 12;
            lblModLimite.Text = "Fecha límite:";
            // 
            // dtpFechaLimite
            // 
            dtpFechaLimite.Format = DateTimePickerFormat.Short;
            dtpFechaLimite.Location = new Point(610, 405);
            helpProvider1.SetHelpString(dtpFechaLimite, "Fecha límite de devolución del préstamo.");
            dtpFechaLimite.Name = "dtpFechaLimite";
            dtpFechaLimite.Size = new Size(120, 23);
            dtpFechaLimite.TabIndex = 13;
            helpProvider1.SetShowHelp(dtpFechaLimite, true);
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(740, 401);
            helpProvider1.SetHelpString(btnModificar, "Guarda los cambios en el movimiento seleccionado.");
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(120, 30);
            btnModificar.TabIndex = 14;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnModificar, true);
            btnModificar.Click += btnModificar_Click;
            // 
            // btnAyuda
            // 
            btnAyuda.Location = new Point(740, 450);
            helpProvider1.SetHelpString(btnAyuda, "Muestra la ayuda de esta pantalla.");
            btnAyuda.Name = "btnAyuda";
            btnAyuda.Size = new Size(120, 30);
            btnAyuda.TabIndex = 15;
            btnAyuda.Text = "Ayuda";
            btnAyuda.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnAyuda, true);
            btnAyuda.Click += btnAyuda_Click;
            // 
            // colFecha
            // 
            colFecha.Name = "colFecha";
            colFecha.Text = "Fecha";
            colFecha.Width = 90;
            // 
            // colTipo
            // 
            colTipo.Name = "colTipo";
            colTipo.Text = "Tipo";
            colTipo.Width = 90;
            // 
            // colUsuario
            // 
            colUsuario.Name = "colUsuario";
            colUsuario.Text = "Usuario";
            colUsuario.Width = 190;
            // 
            // colDepartamento
            // 
            colDepartamento.Name = "colDepartamento";
            colDepartamento.Text = "Departamento";
            colDepartamento.Width = 120;
            // 
            // colLibro
            // 
            colLibro.Name = "colLibro";
            colLibro.Text = "Libro";
            colLibro.Width = 230;
            // 
            // colFechaLimite
            // 
            colFechaLimite.Name = "colFechaLimite";
            colFechaLimite.Text = "Fecha límite";
            colFechaLimite.Width = 90;
            // 
            // FormMovimientos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 500);
            Controls.Add(btnAyuda);
            Controls.Add(btnModificar);
            Controls.Add(dtpFechaLimite);
            Controls.Add(lblModLimite);
            Controls.Add(cmbUsuario);
            Controls.Add(lblModUsuario);
            Controls.Add(dtpFecha);
            Controls.Add(lblModFecha);
            Controls.Add(lblTituloModificar);
            Controls.Add(btnTodos);
            Controls.Add(lblTotal);
            Controls.Add(listView1);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(cmbCampo);
            Controls.Add(lblBuscar);
            Name = "FormMovimientos";
            Text = "Movimientos";
            Load += FormMovimientos_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBuscar;
        private ComboBox cmbCampo;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private ListView listView1;
        private Label lblTotal;
        private Button btnTodos;
        private Label lblTituloModificar;
        private Label lblModFecha;
        private DateTimePicker dtpFecha;
        private Label lblModUsuario;
        private ComboBox cmbUsuario;
        private Label lblModLimite;
        private DateTimePicker dtpFechaLimite;
        private Button btnModificar;
        private Button btnAyuda;
        private ColumnHeader colFecha;
        private ColumnHeader colTipo;
        private ColumnHeader colUsuario;
        private ColumnHeader colDepartamento;
        private ColumnHeader colLibro;
        private ColumnHeader colFechaLimite;
        private HelpProvider helpProvider1;
    }
}
