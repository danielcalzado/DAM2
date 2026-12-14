namespace Biblioteca
{
    partial class FormUsuarios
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDepartamento = new Label();
            txtDepartamento = new TextBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblSancion = new Label();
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
            lblBuscar.Text = "Buscar por nombre:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(150, 20);
            helpProvider1.SetHelpString(txtBuscar, "Escribe parte del nombre del usuario que quieres buscar.");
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
            helpProvider1.SetHelpString(listBox1, "Usuarios dados de alta. Haz clic en uno para ver o modificar sus datos.");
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
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(380, 66);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 5;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(490, 63);
            helpProvider1.SetHelpString(txtNombre, "Nombre completo del usuario. No puede repetirse ni llevar comas.");
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(230, 23);
            txtNombre.TabIndex = 6;
            helpProvider1.SetShowHelp(txtNombre, true);
            // 
            // lblDepartamento
            // 
            lblDepartamento.AutoSize = true;
            lblDepartamento.Location = new Point(380, 106);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new Size(96, 15);
            lblDepartamento.TabIndex = 7;
            lblDepartamento.Text = "Departamento:";
            // 
            // txtDepartamento
            // 
            txtDepartamento.Location = new Point(490, 103);
            helpProvider1.SetHelpString(txtDepartamento, "Departamento al que pertenece el usuario (Informatica, Secretaria...).");
            txtDepartamento.Name = "txtDepartamento";
            txtDepartamento.Size = new Size(230, 23);
            txtDepartamento.TabIndex = 8;
            helpProvider1.SetShowHelp(txtDepartamento, true);
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(380, 146);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(40, 15);
            lblTipo.TabIndex = 9;
            lblTipo.Text = "Tipo:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(490, 143);
            helpProvider1.SetHelpString(cmbTipo, "Tipo de usuario: alumno, profesor o pas. Cambia los días de préstamo y la sanción.");
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(150, 23);
            cmbTipo.TabIndex = 10;
            helpProvider1.SetShowHelp(cmbTipo, true);
            // 
            // lblSancion
            // 
            lblSancion.AutoSize = true;
            lblSancion.Location = new Point(490, 186);
            lblSancion.Name = "lblSancion";
            lblSancion.Size = new Size(5, 15);
            lblSancion.TabIndex = 11;
            lblSancion.Text = "";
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
            // FormUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 450);
            Controls.Add(btnAyuda);
            Controls.Add(btnBorrar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(lblSancion);
            Controls.Add(cmbTipo);
            Controls.Add(lblTipo);
            Controls.Add(txtDepartamento);
            Controls.Add(lblDepartamento);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(lblTotal);
            Controls.Add(listBox1);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Name = "FormUsuarios";
            Text = "Usuarios";
            Load += FormUsuarios_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private ListBox listBox1;
        private Label lblTotal;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDepartamento;
        private TextBox txtDepartamento;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblSancion;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnBorrar;
        private Button btnAyuda;
        private HelpProvider helpProvider1;
    }
}
