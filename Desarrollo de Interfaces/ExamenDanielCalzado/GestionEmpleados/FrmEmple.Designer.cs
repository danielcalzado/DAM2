namespace GestionEmpleados
{
    partial class FrmEmple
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
            txtId = new TextBox();
            txtApellidos = new TextBox();
            txtNombre = new TextBox();
            cmbPuesto = new ComboBox();
            lblExtension = new Label();
            txtExtension = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(157, 37);
            txtId.Margin = new Padding(4, 5, 4, 5);
            txtId.Name = "txtId";
            txtId.Size = new Size(205, 31);
            txtId.TabIndex = 0;
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(157, 98);
            txtApellidos.Margin = new Padding(4, 5, 4, 5);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(205, 31);
            txtApellidos.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(157, 160);
            txtNombre.Margin = new Padding(4, 5, 4, 5);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(205, 31);
            txtNombre.TabIndex = 2;
            // 
            // cmbPuesto
            // 
            cmbPuesto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPuesto.FormattingEnabled = true;
            cmbPuesto.Location = new Point(157, 222);
            cmbPuesto.Margin = new Padding(4, 5, 4, 5);
            cmbPuesto.Name = "cmbPuesto";
            cmbPuesto.Size = new Size(205, 33);
            cmbPuesto.TabIndex = 3;
            // 
            // lblExtension
            // 
            lblExtension.AutoSize = true;
            lblExtension.Location = new Point(22, 283);
            lblExtension.Margin = new Padding(4, 0, 4, 0);
            lblExtension.Name = "lblExtension";
            lblExtension.Size = new Size(0, 25);
            lblExtension.TabIndex = 7;
            // 
            // txtExtension
            // 
            txtExtension.Location = new Point(157, 283);
            txtExtension.Margin = new Padding(4, 5, 4, 5);
            txtExtension.Name = "txtExtension";
            txtExtension.Size = new Size(205, 31);
            txtExtension.TabIndex = 4;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(315, 358);
            btnGuardar.Margin = new Padding(4, 5, 4, 5);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(140, 53);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(22, 358);
            btnCancelar.Margin = new Padding(4, 5, 4, 5);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(140, 53);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 44);
            label1.Name = "label1";
            label1.Size = new Size(31, 25);
            label1.TabIndex = 10;
            label1.Text = "id:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 103);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 11;
            label2.Text = "Apellidos:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 160);
            label3.Name = "label3";
            label3.Size = new Size(82, 25);
            label3.TabIndex = 12;
            label3.Text = "Nombre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 222);
            label4.Name = "label4";
            label4.Size = new Size(70, 25);
            label4.TabIndex = 13;
            label4.Text = "Puesto:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 284);
            label5.Name = "label5";
            label5.Size = new Size(91, 25);
            label5.TabIndex = 14;
            label5.Text = "Extensión:";
            // 
            // FrmEmpleado
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 447);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtExtension);
            Controls.Add(lblExtension);
            Controls.Add(cmbPuesto);
            Controls.Add(txtNombre);
            Controls.Add(txtApellidos);
            Controls.Add(txtId);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEmpleado";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Empleado";
            Load += FrmEmpleado_Load;
            ResumeLayout(false);
            PerformLayout();
        }
        private TextBox txtId;
        private TextBox txtApellidos;
        private TextBox txtNombre;
        private ComboBox cmbPuesto;
        private Label lblExtension;
        private TextBox txtExtension;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
