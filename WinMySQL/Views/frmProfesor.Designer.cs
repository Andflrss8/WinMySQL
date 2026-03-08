namespace WinMySQL.Views
{
    partial class frmProfesor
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
            label2 = new Label();
            label3 = new Label();
            cbArea = new ComboBox();
            tbSalario = new TrackBar();
            lblSalario = new Label();
            btnAceptar = new Button();
            txtNombre = new TextBox();
            ((System.ComponentModel.ISupportInitialize)tbSalario).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 44);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(412, 51);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 2;
            label2.Text = "Salario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(61, 140);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 4;
            label3.Text = "Area";
            // 
            // cbArea
            // 
            cbArea.FormattingEnabled = true;
            cbArea.Items.AddRange(new object[] { "Ciencias de la salud", "Artes y Humanidades", "Ciencias sociales y juridicas", "Ciencias basicas y matematicas", "Ingenieria e informatica", "Economia y contaduria" });
            cbArea.Location = new Point(61, 167);
            cbArea.Name = "cbArea";
            cbArea.Size = new Size(298, 23);
            cbArea.TabIndex = 5;
            cbArea.Text = "Ciencias de la salud";
            // 
            // tbSalario
            // 
            tbSalario.LargeChange = 500;
            tbSalario.Location = new Point(416, 82);
            tbSalario.Maximum = 80000;
            tbSalario.Minimum = 30000;
            tbSalario.Name = "tbSalario";
            tbSalario.Size = new Size(285, 45);
            tbSalario.TabIndex = 6;
            tbSalario.Value = 30000;
            tbSalario.Scroll += tbSalario_Scroll;
            // 
            // lblSalario
            // 
            lblSalario.AutoSize = true;
            lblSalario.Location = new Point(725, 82);
            lblSalario.Name = "lblSalario";
            lblSalario.Size = new Size(37, 15);
            lblSalario.TabIndex = 7;
            lblSalario.Text = "30000";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(424, 167);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(87, 26);
            btnAceptar.TabIndex = 8;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(57, 82);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(257, 23);
            txtNombre.TabIndex = 9;
            // 
            // frmProfesor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(788, 226);
            Controls.Add(txtNombre);
            Controls.Add(btnAceptar);
            Controls.Add(lblSalario);
            Controls.Add(tbSalario);
            Controls.Add(cbArea);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmProfesor";
            Text = "Profesor";
            ((System.ComponentModel.ISupportInitialize)tbSalario).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cbArea;
        private TrackBar tbSalario;
        private Label lblSalario;
        private Button btnAceptar;
        private TextBox txtNombre;
    }
}