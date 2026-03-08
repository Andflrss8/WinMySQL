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
    public partial class frmAlumno : Form
    {
        int id = 0;
        bool updating = false;
        Datos dt = new Datos();
        public frmAlumno()
        {
            InitializeComponent();
        }

        public frmAlumno(int id, string nombre, int añoIngreso, string carrera)
        {
            InitializeComponent();
            this.id = id;
            txtNombre.Text = nombre;
            cbAño.Text = añoIngreso + "";
            cbCarrera.Text = carrera;
            updating = true;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (updating == false)
            {
                bool resultado = dt.EjecutarComando(
                $"Insert into Alumnos (nombre, añoIngreso, carrera)" +
                $"values('{txtNombre.Text}','{int.Parse(cbAño.Text)}','{cbCarrera.Text}')");

                if (resultado)
                {
                    MessageBox.Show("Alumno agregado correctamente");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al agregar alumno");
                }
            }
            else
            {
                bool resultado = dt.EjecutarComando(
                    $"Update Alumnos set nombre='{txtNombre.Text}', añoIngreso='{int.Parse(cbAño.Text)}', carrera = '{cbCarrera.Text}'" +
                    $"Where idAlumno={id}");

                if (resultado)
                {
                    MessageBox.Show("Alumno actualizado correctamente");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al actualizar alumno");
                }
            }
        }
    }
}
