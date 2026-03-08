namespace WinMySQL.Views
{
    partial class frmAlumnos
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
            splAlumnos = new SplitContainer();
            btnAgregarAlumno = new Button();
            txtAlumno = new TextBox();
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            actualizarDatosToolStripMenuItem = new ToolStripMenuItem();
            eliminarToolStripMenuItem = new ToolStripMenuItem();
            dgvAlumnos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splAlumnos).BeginInit();
            splAlumnos.Panel1.SuspendLayout();
            splAlumnos.Panel2.SuspendLayout();
            splAlumnos.SuspendLayout();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            SuspendLayout();
            // 
            // splAlumnos
            // 
            splAlumnos.Dock = DockStyle.Fill;
            splAlumnos.Location = new Point(0, 0);
            splAlumnos.Name = "splAlumnos";
            splAlumnos.Orientation = Orientation.Horizontal;
            // 
            // splAlumnos.Panel1
            // 
            splAlumnos.Panel1.Controls.Add(btnAgregarAlumno);
            splAlumnos.Panel1.Controls.Add(txtAlumno);
            splAlumnos.Panel1.Controls.Add(label1);
            splAlumnos.Panel1.Controls.Add(menuStrip1);
            // 
            // splAlumnos.Panel2
            // 
            splAlumnos.Panel2.Controls.Add(dgvAlumnos);
            splAlumnos.Size = new Size(800, 450);
            splAlumnos.SplitterDistance = 134;
            splAlumnos.TabIndex = 0;
            // 
            // btnAgregarAlumno
            // 
            btnAgregarAlumno.Location = new Point(633, 78);
            btnAgregarAlumno.Name = "btnAgregarAlumno";
            btnAgregarAlumno.Size = new Size(75, 23);
            btnAgregarAlumno.TabIndex = 2;
            btnAgregarAlumno.Text = "Agregar";
            btnAgregarAlumno.UseVisualStyleBackColor = true;
            btnAgregarAlumno.Click += btnAgregarAlumno_Click;
            // 
            // txtAlumno
            // 
            txtAlumno.Location = new Point(68, 72);
            txtAlumno.Name = "txtAlumno";
            txtAlumno.Size = new Size(437, 23);
            txtAlumno.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 42);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 0;
            label1.Text = "Buscar";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { actualizarDatosToolStripMenuItem, eliminarToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // actualizarDatosToolStripMenuItem
            // 
            actualizarDatosToolStripMenuItem.Name = "actualizarDatosToolStripMenuItem";
            actualizarDatosToolStripMenuItem.Size = new Size(104, 20);
            actualizarDatosToolStripMenuItem.Text = "Actualizar Datos";
            actualizarDatosToolStripMenuItem.Click += actualizarDatosToolStripMenuItem_Click;
            // 
            // eliminarToolStripMenuItem
            // 
            eliminarToolStripMenuItem.Name = "eliminarToolStripMenuItem";
            eliminarToolStripMenuItem.Size = new Size(62, 20);
            eliminarToolStripMenuItem.Text = "Eliminar";
            eliminarToolStripMenuItem.Click += eliminarToolStripMenuItem_Click;
            // 
            // dgvAlumnos
            // 
            dgvAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlumnos.Dock = DockStyle.Fill;
            dgvAlumnos.Location = new Point(0, 0);
            dgvAlumnos.Name = "dgvAlumnos";
            dgvAlumnos.Size = new Size(800, 312);
            dgvAlumnos.TabIndex = 0;
            dgvAlumnos.CellContentDoubleClick += dgvAlumnos_CellContentDoubleClick;
            // 
            // frmAlumnos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splAlumnos);
            MainMenuStrip = menuStrip1;
            Name = "frmAlumnos";
            Text = "Alumnos";
            Load += frmAlumnos_Load;
            splAlumnos.Panel1.ResumeLayout(false);
            splAlumnos.Panel1.PerformLayout();
            splAlumnos.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splAlumnos).EndInit();
            splAlumnos.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splAlumnos;
        private DataGridView dgvAlumnos;
        private Label label1;
        private TextBox txtAlumno;
        private Button btnAgregarAlumno;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem actualizarDatosToolStripMenuItem;
        private ToolStripMenuItem eliminarToolStripMenuItem;
    }
}