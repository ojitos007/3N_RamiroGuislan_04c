using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3N_RamiroGuislan_04c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btBorrar_Click(object sender, EventArgs e)
        {
            tbEdad.Clear();
            tbNombre.Clear();
            tbApellidos.Clear();
            tbTelefono.Clear();
            tbEstatura.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;


        }

        private void btGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellidos = tbApellidos.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string telefono = tbTelefono.Text;
            string genero = "";
            if (rbMasculino.Checked)
            { 
            
                genero = "Masculino";
            }
            else if (rbFemenino.Checked)
            {
                genero = "femenino";
            }
            string datos = $"Nombre: {nombre}\r\nApellidos: {apellidos}\r\n" +
                $"Edad: {edad}\r\nEstatura: {estatura}\r\nTelefono: {telefono}\r\n" +
                $"genero: {genero}\r\n";
            MessageBox.Show(datos, "Valores Registrados",
                MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
}

