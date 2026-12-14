namespace Biblioteca
{
    partial class FormLibros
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
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            listBox1 = new ListBox();
            lblTotal = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblTitulo = new Label();
            txtTitulo = new TextBox();
            lblUbicacion = new Label();
            cmbUbicacion = new ComboBox();
            lblEstado = new Label();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnBorrar = new Button();
            btnAyuda = new Button();
            helpProvider1 = new HelpProvider();
            SuspendLayout();
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(20, 23);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(131, 15);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar por título:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(150, 20);
            helpProvider1.SetHelpString(txtBuscar, "Escribe parte del título del libro que quieres buscar.");
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(190, 23);
            txtBuscar.TabIndex = 1;
            helpProvider1.SetShowHelp(txtBuscar, true);
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(350, 18);
            helpProvider1.SetHelpString(btnBuscar, "Muestra los que contienen el texto escrito. Si está vacío muestra todos.");
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(90, 30);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnBuscar, true);
            btnBuscar.Click += btnBuscar_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(20, 60);
            helpProvider1.SetHelpString(listBox1, "Libros dados de alta. Haz clic en uno para ver o modificar sus datos.");
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(320, 334);
            listBox1.TabIndex = 3;
            helpProvider1.SetShowHelp(listBox1, true);
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(20, 405);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(5, 15);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(380, 66);
            lblId.Name = "lblId";
            lblId.Size = new Size(103, 15);
            lblId.TabIndex = 5;
            lblId.Text = "Identificador:";
            // 
            // txtId
            // 
            txtId.Location = new Point(490, 63);
            helpProvider1.SetHelpString(txtId, "Código numérico del libro. No puede haber dos libros con el mismo.");
            txtId.Name = "txtId";
            txtId.Size = new Size(120, 23);
            txtId.TabIndex = 6;
            helpProvider1.SetShowHelp(txtId, true);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(380, 106);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(54, 15);
            lblTitulo.TabIndex = 7;
            lblTitulo.Text = "Título:";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(490, 103);
            helpProvider1.SetHelpString(txtTitulo, "Título del libro. No puede llevar comas.");
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(230, 23);
            txtTitulo.TabIndex = 8;
            helpProvider1.SetShowHelp(txtTitulo, true);
            // 
            // lblUbicacion
            // 
            lblUbicacion.AutoSize = true;
            lblUbicacion.Location = new Point(380, 146);
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Size = new Size(75, 15);
            lblUbicacion.TabIndex = 9;
            lblUbicacion.Text = "Ubicación:";
            // 
            // cmbUbicacion
            // 
            cmbUbicacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUbicacion.FormattingEnabled = true;
            cmbUbicacion.Location = new Point(490, 143);
            helpProvider1.SetHelpString(cmbUbicacion, "Dónde está el libro: sala o almacen. Cambia los días de préstamo.");
            cmbUbicacion.Name = "cmbUbicacion";
            cmbUbicacion.Size = new Size(150, 23);
            cmbUbicacion.TabIndex = 10;
            helpProvider1.SetShowHelp(cmbUbicacion, true);
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(490, 186);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(5, 15);
            lblEstado.TabIndex = 11;
            lblEstado.Text = "";
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(380, 228);
            helpProvider1.SetHelpString(btnNuevo, "Limpia los campos para dar de alta uno nuevo.");
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(110, 30);
            btnNuevo.TabIndex = 12;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnNuevo, true);
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(500, 228);
            helpProvider1.SetHelpString(btnGuardar, "Da de alta uno nuevo o guarda los cambios del seleccionado.");
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 30);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnGuardar, true);
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(620, 228);
            helpProvider1.SetHelpString(btnBorrar, "Borra el seleccionado en la lista.");
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(110, 30);
            btnBorrar.TabIndex = 14;
            btnBorrar.Text = "Borrar";
            btnBorrar.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnBorrar, true);
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnAyuda
            // 
            btnAyuda.Location = new Point(620, 400);
            helpProvider1.SetHelpString(btnAyuda, "Muestra la ayuda de esta pantalla.");
            btnAyuda.Name = "btnAyuda";
            btnAyuda.Size = new Size(110, 30);
            btnAyuda.TabIndex = 15;
            btnAyuda.Text = "Ayuda";
            btnAyuda.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnAyuda, true);
            btnAyuda.Click += btnAyuda_Click;
            // 
            // FormLibros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 450);
            Controls.Add(btnAyuda);
            Controls.Add(btnBorrar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(lblEstado);
            Controls.Add(cmbUbicacion);
            Controls.Add(lblUbicacion);
            Controls.Add(txtTitulo);
            Controls.Add(lblTitulo);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(lblTotal);
            Controls.Add(listBox1);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Name = "FormLibros";
            Text = "Libros";
            Load += FormLibros_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private ListBox listBox1;
        private Label lblTotal;
        private Label lblId;
        private TextBox txtId;
        private Label lblTitulo;
        private TextBox txtTitulo;
        private Label lblUbicacion;
        private ComboBox cmbUbicacion;
        private Label lblEstado;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnBorrar;
        private Button btnAyuda;
        private HelpProvider helpProvider1;
    }
}
