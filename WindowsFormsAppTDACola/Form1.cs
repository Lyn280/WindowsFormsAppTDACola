using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppTDACola
{
    public partial class Form1 : Form
    {
        Cola colar = new Cola(6);
        public Form1()

        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Encolar_Click(object sender, EventArgs e)
        {
            colar.Insertar(Convert.ToInt32(textDatos.Text));
            resultado.Text = colar.MostrarCola();
            textDatos.Text = "";
        }

        private void Desencolar_Click(object sender, EventArgs e)
        {
            colar.Eliminar();
            resultado.Text = colar.MostrarCola();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("El peek es: " + colar.Peek().ToString());
        }

        private void Vacia_Click(object sender, EventArgs e)
        {

            if (colar.EstaVacia())
            {
                MessageBox.Show("La cola está vacía.");
            }
            else
            {
                MessageBox.Show("La cola no está vacía.");
            }
        }
    }
}
