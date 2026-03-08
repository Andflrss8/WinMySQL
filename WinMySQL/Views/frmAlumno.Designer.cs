namespace WinMySQL.Views
{
    partial class frmAlumno
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtNombre = new TextBox();
            label2 = new Label();
            cbAño = new ComboBox();
            label3 = new Label();
            cbCarrera = new ComboBox();
            btnAceptar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 31);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(47, 49);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(333, 23);
            txtNombre.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(419, 31);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 2;
            label2.Text = "Año Ingreso";
            // 
            // cbAño
            // 
            cbAño.FormattingEnabled = true;
            cbAño.Items.AddRange(new object[] { "2018", "2019", "2020", "2021", "2022", "2023", "2024", "2025", "2026" });
            cbAño.Location = new Point(419, 49);
            cbAño.Name = "cbAño";
            cbAño.Size = new Size(121, 23);
            cbAño.TabIndex = 3;
            cbAño.Text = "2018";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 105);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 4;
            label3.Text = "Carrera";
            // 
            // cbCarrera
            // 
            cbCarrera.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCarrera.FormattingEnabled = true;
            cbCarrera.Items.AddRange(new object[] { "Medicina", "Ing. Sistemas computacionales", "Ing. Civil", "Derecho", "Ing. Mecánica", "Psicologia", "Odontología", "Ing. Mecatrónica", "Ing. Electrónica", "Administración de empresas", "Arquitectura", "Contaduria", "Economía", "Ing. Electrica" });
            cbCarrera.Location = new Point(47, 133);
            cbCarrera.Name = "cbCarrera";
            cbCarrera.Size = new Size(247, 23);
            cbCarrera.TabIndex = 5;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(419, 133);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 6;
            btnAceptar.Text = "btnAceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // frmAlumno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(586, 185);
            Controls.Add(btnAceptar);
            Controls.Add(cbCarrera);
            Controls.Add(label3);
            Controls.Add(cbAño);
            Controls.Add(label2);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Name = "frmAlumno";
            Text = "Alumno";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNombre;
        private Label label2;
        private ComboBox cbAño;
        private Label label3;
        private ComboBox cbCarrera;
        private Button btnAceptar;
    }
}