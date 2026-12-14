namespace GestionEmpleados
{
    partial class FrmBase
    {
        private System.ComponentModel.IContainer components = null;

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
            gbTipos = new GroupBox();
            btnNuevo = new Button();
            gbEmpleados = new GroupBox();
            lvEmpleados = new ListView();
            colId = new ColumnHeader();
            colApellidos = new ColumnHeader();
            colNombre = new ColumnHeader();
            colExtension = new ColumnHeader();
            gbEmpleados.SuspendLayout();
            SuspendLayout();

            gbTipos.Location = new Point(12, 12);
            gbTipos.Name = "gbTipos";
            gbTipos.Size = new Size(240, 320);
            gbTipos.TabIndex = 0;
            gbTipos.TabStop = false;
            gbTipos.Text = "Tipos de Empleados";

            btnNuevo.Location = new Point(12, 345);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(240, 35);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "Nuevo Empleado";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;

            gbEmpleados.Controls.Add(lvEmpleados);
            gbEmpleados.Location = new Point(268, 12);
            gbEmpleados.Name = "gbEmpleados";
            gbEmpleados.Size = new Size(460, 368);
            gbEmpleados.TabIndex = 2;
            gbEmpleados.TabStop = false;
            gbEmpleados.Text = "Empleados";

            lvEmpleados.Columns.AddRange(new ColumnHeader[] { colId, colApellidos, colNombre, colExtension });
            lvEmpleados.FullRowSelect = true;
            lvEmpleados.GridLines = true;
            lvEmpleados.HideSelection = false;
            lvEmpleados.Location = new Point(12, 25);
            lvEmpleados.MultiSelect = false;
            lvEmpleados.Name = "lvEmpleados";
            lvEmpleados.Size = new Size(436, 330);
            lvEmpleados.TabIndex = 0;
            lvEmpleados.UseCompatibleStateImageBehavior = false;
            lvEmpleados.View = View.Details;
            lvEmpleados.SelectedIndexChanged += lvEmpleados_SelectedIndexChanged;

            colId.Text = "ID";
            colId.Width = 55;
            colApellidos.Text = "Apellidos";
            colApellidos.Width = 140;
            colNombre.Text = "Nombre";
            colNombre.Width = 130;
            colExtension.Text = "Extensión";
            colExtension.Width = 95;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 394);
            Controls.Add(gbEmpleados);
            Controls.Add(btnNuevo);
            Controls.Add(gbTipos);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Selección de Tipo de Empleado";
            Load += Form1_Load;
            gbEmpleados.ResumeLayout(false);
            ResumeLayout(false);
        }

        private GroupBox gbTipos;
        private Button btnNuevo;
        private GroupBox gbEmpleados;
        private ListView lvEmpleados;
        private ColumnHeader colId;
        private ColumnHeader colApellidos;
        private ColumnHeader colNombre;
        private ColumnHeader colExtension;
    }
}
