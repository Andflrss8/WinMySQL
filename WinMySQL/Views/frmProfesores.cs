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
    public partial class frmProfesores : Form
    {
        Datos datos = new Datos();
        DataSet ds = new DataSet();
        public frmProfesores()
        {
            InitializeComponent();
        }

        public void CargarDatos()
        {
            try
            {
                ds = datos.Ejecutar("Select * from Profesores");
                if (ds != null)
                {
                    dgvProfesores.DataSource = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAgregarProfesor_Click(object sender, EventArgs e)
        {
            frmProfesor profesor = new frmProfesor();
            profesor.ShowDialog();
        }

        private void frmProfesores_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void dgvProfesores_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            MessageBox.Show($"ID: {dgvProfesores.CurrentRow.Cells[0].Value}");
            frmProfesor materia = new frmProfesor(
                Convert.ToInt32(dgvProfesores.CurrentRow.Cells[0].Value),
                dgvProfesores.CurrentRow.Cells[1].Value.ToString(),
                int.Parse(dgvProfesores.CurrentRow.Cells[2].Value.ToString()),
                dgvProfesores.CurrentRow.Cells[3].Value.ToString());
            materia.ShowDialog();
        }

        private void actualizarDatosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int idProfesor = Convert.ToInt32(dgvProfesores.CurrentRow.Cells[0].Value);
            if (MessageBox.Show("Deseas eliminar el profesor: " + dgvProfesores.CurrentRow.Cells[1].Value.ToString(),
                "Sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bool f = datos.EjecutarComando($"Delete from Profesores where idProfesor=" + $"{idProfesor}");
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
