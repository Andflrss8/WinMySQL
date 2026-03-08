using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinMySQL.Clases;

namespace WinMySQL.Views
{
    public partial class frmAlumnos : Form
    {
        Datos datos = new Datos();
        DataSet ds = new DataSet();
        public frmAlumnos()
        {
            InitializeComponent();
        }

        public void CargarDatos()
        {
            try
            {
                ds = datos.Ejecutar("Select * from Alumnos");
                if (ds != null)
                {
                    dgvAlumnos.DataSource = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmAlumnos_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void btnAgregarAlumno_Click(object sender, EventArgs e)
        {
            frmAlumno alumno = new frmAlumno();
            alumno.Show();
        }

        private void dgvAlumnos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            MessageBox.Show($"ID: {dgvAlumnos.CurrentRow.Cells[0].Value}");
            frmAlumno materia = new frmAlumno(
                Convert.ToInt32(dgvAlumnos.CurrentRow.Cells[0].Value),
                dgvAlumnos.CurrentRow.Cells[1].Value.ToString(),
                int.Parse(dgvAlumnos.CurrentRow.Cells[2].Value.ToString()),
                dgvAlumnos.CurrentRow.Cells[3].Value.ToString());
            materia.ShowDialog();
        }

        private void actualizarDatosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int idAlumno = Convert.ToInt32(dgvAlumnos.CurrentRow.Cells[0].Value);
            if (MessageBox.Show("Deseas eliminar al alumno: " + dgvAlumnos.CurrentRow.Cells[1].Value.ToString(),
                "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool f = datos.EjecutarComando($"Delete from Alumnos where idAlumno=" + $"{idAlumno}");
                if (f)
                {
                    MessageBox.Show("Registro eliminado", "Sistema");
                }
                else
                {
                    MessageBox.Show("Error al eliminar el registro");
                }
            }
        }
    }
}
