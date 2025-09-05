using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace _3MLIDTS_ErickConde_04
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

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            tbNombre.Clear();
            tbApellido.Clear();
            tbEstattura.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellido = tbApellido.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstattura.Text;
            string telefono = tbTelefono.Text;
            //jjj
            string genero = " ";
            if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            else if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            if (!string.IsNullOrEmpty(tbNombre.Text)&&!string.IsNullOrEmpty(tbApellido.Text)&&!string.IsNullOrEmpty(tbEstattura.Text)&&!string.IsNullOrEmpty(tbTelefono.Text)&&!string.IsNullOrEmpty(tbEdad.Text) ){ 
            string datos = $"Nombre:{nombre}\r\n Apellidos{apellido}\r\nEstatura{estatura}\n\relefono{telefono}\r\nEdad{edad}\r\n";
            MessageBox.Show(datos, "informaci{on de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string ruta = @"C:\Users\Alex Conde\Desktop\charlilalo\Edwin";
                bool archivoExite = File.Exists(ruta);
                using (StreamWriter writter = new StreamWriter(ruta, true)) 
                { if(archivoExite)
                    {
                        writter.WriteLine();
                    }
                    writter.WriteLine(datos);
                    //writter.Close();
                }
            }
        else {
         MessageBox.Show("informacion en blanco", "informaci{on de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        }
    }
}
