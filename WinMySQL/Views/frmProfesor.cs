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
    public partial class frmProfesor : Form
    {
        int id = 0;
        bool updating = false;
        Datos dt = new Datos();
        public frmProfesor()
        {
            InitializeComponent();
            lblSalario.Text = tbSalario.Value.ToString();
        }

        public frmProfesor(int id, string nombre, int salario, string area)
        {
            InitializeComponent();
            this.id = id;
            txtNombre.Text = nombre;
            tbSalario.Value = salario;
            lblSalario.Text = tbSalario.Value.ToString();
            
            cbArea.Text = area;
            updating = true;
        }

        private void tbSalario_Scroll(object sender, EventArgs e)
        {
            lblSalario.Text = tbSalario.Value.ToString();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (updating == false)
            {
                bool resultado = dt.EjecutarComando(
                $"Insert into Profesores (nombre, salario, area)" +
                $"values('{txtNombre.Text}','{int.Parse(lblSalario.Text)}', '{cbArea.Text}')");

                if (resultado)
                {
                    MessageBox.Show("Profesor agregado correctamente");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al agregar profesor");
                }
            }
            else
            {
                bool resultado = dt.EjecutarComando(
                    $"Update Profesores set nombre='{txtNombre.Text}', salario='{int.Parse(lblSalario.Text)}', area='{cbArea.Text}'" +
                    $"Where idProfesor={id}");

                if (resultado)
                {
                    MessageBox.Show("Profesor actualizado correctamente");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al actualizar profesor");
                }
            }

        }
    }
}
