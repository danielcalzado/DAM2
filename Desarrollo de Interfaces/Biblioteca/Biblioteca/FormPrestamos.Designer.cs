namespace Biblioteca
{
    partial class FormPrestamos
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
            lblFecha = new Label();
            dateTimePicker1 = new DateTimePicker();
            lblTituloPrestamo = new Label();
            lblUsuario = new Label();
            cmbUsuario = new ComboBox();
            lblInfoUsuario = new Label();
            lblLibroLibre = new Label();
            cmbLibroLibre = new ComboBox();
            btnPrestar = new Button();
            lblTituloDevolucion = new Label();
            lblLibroPrestado = new Label();
            cmbLibroPrestado = new ComboBox();
            lblInfoDevolucion = new Label();
            btnDevolver = new Button();
            btnAyuda = new Button();
            helpProvider1 = new HelpProvider();
            SuspendLayout();
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(20, 23);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(159, 15);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha de la operación:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(170, 20);
            helpProvider1.SetHelpString(dateTimePicker1, "Día en que se hace el préstamo o la devolución. Por defecto es hoy.");
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(120, 23);
            dateTimePicker1.TabIndex = 1;
            helpProvider1.SetShowHelp(dateTimePicker1, true);
            // 
            // lblTituloPrestamo
            // 
            lblTituloPrestamo.AutoSize = true;
            lblTituloPrestamo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloPrestamo.Location = new Point(20, 70);
            lblTituloPrestamo.Name = "lblTituloPrestamo";
            lblTituloPrestamo.Size = new Size(61, 15);
            lblTituloPrestamo.TabIndex = 2;
            lblTituloPrestamo.Text = "Préstamo";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(20, 103);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(61, 15);
            lblUsuario.TabIndex = 3;
            lblUsuario.Text = "Usuario:";
            // 
            // cmbUsuario
            // 
            cmbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsuario.FormattingEnabled = true;
            cmbUsuario.Location = new Point(120, 100);
            helpProvider1.SetHelpString(cmbUsuario, "Usuario que se lleva el libro. Si está sancionado no puede sacar libros.");
            cmbUsuario.Name = "cmbUsuario";
            cmbUsuario.Size = new Size(300, 23);
            cmbUsuario.TabIndex = 4;
            helpProvider1.SetShowHelp(cmbUsuario, true);
            cmbUsuario.SelectedIndexChanged += cmbUsuario_SelectedIndexChanged;
            // 
            // lblInfoUsuario
            // 
            lblInfoUsuario.AutoSize = true;
            lblInfoUsuario.Location = new Point(430, 103);
            lblInfoUsuario.Name = "lblInfoUsuario";
            lblInfoUsuario.Size = new Size(5, 15);
            lblInfoUsuario.TabIndex = 5;
            lblInfoUsuario.Text = "";
            // 
            // lblLibroLibre
            // 
            lblLibroLibre.AutoSize = true;
            lblLibroLibre.Location = new Point(20, 143);
            lblLibroLibre.Name = "lblLibroLibre";
            lblLibroLibre.Size = new Size(47, 15);
            lblLibroLibre.TabIndex = 6;
            lblLibroLibre.Text = "Libro:";
            // 
            // cmbLibroLibre
            // 
            cmbLibroLibre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLibroLibre.FormattingEnabled = true;
            cmbLibroLibre.Location = new Point(120, 140);
            helpProvider1.SetHelpString(cmbLibroLibre, "Libros disponibles (no prestados).");
            cmbLibroLibre.Name = "cmbLibroLibre";
            cmbLibroLibre.Size = new Size(300, 23);
            cmbLibroLibre.TabIndex = 7;
            helpProvider1.SetShowHelp(cmbLibroLibre, true);
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(120, 180);
            helpProvider1.SetHelpString(btnPrestar, "Presta el libro al usuario y calcula la fecha límite de devolución.");
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(110, 30);
            btnPrestar.TabIndex = 8;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnPrestar, true);
            btnPrestar.Click += btnPrestar_Click;
            // 
            // lblTituloDevolucion
            // 
            lblTituloDevolucion.AutoSize = true;
            lblTituloDevolucion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloDevolucion.Location = new Point(20, 250);
            lblTituloDevolucion.Name = "lblTituloDevolucion";
            lblTituloDevolucion.Size = new Size(75, 15);
            lblTituloDevolucion.TabIndex = 9;
            lblTituloDevolucion.Text = "Devolución";
            // 
            // lblLibroPrestado
            // 
            lblLibroPrestado.AutoSize = true;
            lblLibroPrestado.Location = new Point(20, 283);
            lblLibroPrestado.Name = "lblLibroPrestado";
            lblLibroPrestado.Size = new Size(47, 15);
            lblLibroPrestado.TabIndex = 10;
            lblLibroPrestado.Text = "Libro:";
            // 
            // cmbLibroPrestado
            // 
            cmbLibroPrestado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLibroPrestado.FormattingEnabled = true;
            cmbLibroPrestado.Location = new Point(120, 280);
            helpProvider1.SetHelpString(cmbLibroPrestado, "Libros prestados ahora mismo, con el usuario que los tiene.");
            cmbLibroPrestado.Name = "cmbLibroPrestado";
            cmbLibroPrestado.Size = new Size(300, 23);
            cmbLibroPrestado.TabIndex = 11;
            helpProvider1.SetShowHelp(cmbLibroPrestado, true);
            cmbLibroPrestado.SelectedIndexChanged += cmbLibroPrestado_SelectedIndexChanged;
            // 
            // lblInfoDevolucion
            // 
            lblInfoDevolucion.AutoSize = true;
            lblInfoDevolucion.Location = new Point(430, 283);
            lblInfoDevolucion.Name = "lblInfoDevolucion";
            lblInfoDevolucion.Size = new Size(5, 15);
            lblInfoDevolucion.TabIndex = 12;
            lblInfoDevolucion.Text = "";
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(120, 320);
            helpProvider1.SetHelpString(btnDevolver, "Registra la devolución. Si es tarde se sanciona al usuario.");
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(110, 30);
            btnDevolver.TabIndex = 13;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnDevolver, true);
            btnDevolver.Click += btnDevolver_Click;
            // 
            // btnAyuda
            // 
            btnAyuda.Location = new Point(620, 400);
            helpProvider1.SetHelpString(btnAyuda, "Muestra la ayuda de esta pantalla.");
            btnAyuda.Name = "btnAyuda";
            btnAyuda.Size = new Size(110, 30);
            btnAyuda.TabIndex = 14;
            btnAyuda.Text = "Ayuda";
            btnAyuda.UseVisualStyleBackColor = true;
            helpProvider1.SetShowHelp(btnAyuda, true);
            btnAyuda.Click += btnAyuda_Click;
            // 
            // FormPrestamos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 450);
            Controls.Add(btnAyuda);
            Controls.Add(btnDevolver);
            Controls.Add(lblInfoDevolucion);
            Controls.Add(cmbLibroPrestado);
            Controls.Add(lblLibroPrestado);
            Controls.Add(lblTituloDevolucion);
            Controls.Add(btnPrestar);
            Controls.Add(cmbLibroLibre);
            Controls.Add(lblLibroLibre);
            Controls.Add(lblInfoUsuario);
            Controls.Add(cmbUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(lblTituloPrestamo);
            Controls.Add(dateTimePicker1);
            Controls.Add(lblFecha);
            Name = "FormPrestamos";
            Text = "Préstamos y devoluciones";
            Load += FormPrestamos_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFecha;
        private DateTimePicker dateTimePicker1;
        private Label lblTituloPrestamo;
        private Label lblUsuario;
        private ComboBox cmbUsuario;
        private Label lblInfoUsuario;
        private Label lblLibroLibre;
        private ComboBox cmbLibroLibre;
        private Button btnPrestar;
        private Label lblTituloDevolucion;
        private Label lblLibroPrestado;
        private ComboBox cmbLibroPrestado;
        private Label lblInfoDevolucion;
        private Button btnDevolver;
        private Button btnAyuda;
        private HelpProvider helpProvider1;
    }
}
