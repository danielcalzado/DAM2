namespace Biblioteca
{
    partial class FormPrincipal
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
            menuStrip1 = new MenuStrip();
            mnuFichero = new ToolStripMenuItem();
            mnuUsuarios = new ToolStripMenuItem();
            mnuLibros = new ToolStripMenuItem();
            mnuPrestamos = new ToolStripMenuItem();
            mnuMovimientos = new ToolStripMenuItem();
            mnuAyuda = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuFichero, mnuUsuarios, mnuLibros, mnuPrestamos, mnuMovimientos, mnuAyuda });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(900, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuFichero
            // 
            mnuFichero.DropDownItems.AddRange(new ToolStripItem[] { mnuSalir });
            mnuFichero.Name = "mnuFichero";
            mnuFichero.Size = new Size(66, 20);
            mnuFichero.Text = "Fichero";
            // 
            // mnuUsuarios
            // 
            mnuUsuarios.Name = "mnuUsuarios";
            mnuUsuarios.Size = new Size(74, 20);
            mnuUsuarios.Text = "Usuarios";
            mnuUsuarios.Click += mnuUsuarios_Click;
            // 
            // mnuLibros
            // 
            mnuLibros.Name = "mnuLibros";
            mnuLibros.Size = new Size(58, 20);
            mnuLibros.Text = "Libros";
            mnuLibros.Click += mnuLibros_Click;
            // 
            // mnuPrestamos
            // 
            mnuPrestamos.Name = "mnuPrestamos";
            mnuPrestamos.Size = new Size(82, 20);
            mnuPrestamos.Text = "Préstamos";
            mnuPrestamos.Click += mnuPrestamos_Click;
            // 
            // mnuMovimientos
            // 
            mnuMovimientos.Name = "mnuMovimientos";
            mnuMovimientos.Size = new Size(98, 20);
            mnuMovimientos.Text = "Movimientos";
            mnuMovimientos.Click += mnuMovimientos_Click;
            // 
            // mnuAyuda
            // 
            mnuAyuda.Name = "mnuAyuda";
            mnuAyuda.Size = new Size(50, 20);
            mnuAyuda.Text = "Ayuda";
            mnuAyuda.Click += mnuAyuda_Click;
            // 
            // mnuSalir
            // 
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(180, 22);
            mnuSalir.Text = "Salir";
            mnuSalir.Click += mnuSalir_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FormPrincipal";
            Text = "Biblioteca";
            Load += FormPrincipal_Load;
            FormClosing += FormPrincipal_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuFichero;
        private ToolStripMenuItem mnuUsuarios;
        private ToolStripMenuItem mnuLibros;
        private ToolStripMenuItem mnuPrestamos;
        private ToolStripMenuItem mnuMovimientos;
        private ToolStripMenuItem mnuAyuda;
        private ToolStripMenuItem mnuSalir;
    }
}
