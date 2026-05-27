using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exam_Tito_51
{
    public partial class Form2 : Form
    {
        public object Textnota1 { get; private set; }
        public object Textnota2 { get; private set; }
        public object Textnota3 { get; private set; }

        public Form2()
        {
            InitializeComponent();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(Textnota1.Text); // aquí estamos guardando una variable utilizando nuestro TextBox
            byte nota2 = byte.Parse(Textnota2.Text); // aquí estamos guardando una variable utilizando nuestro TextBox
            byte nota3 = byte.Parse(Textnota3.Text); // aquí estamos guardando una variable utilizando nuestro TextBox
            float Promedio = ((nota1 + nota2 + nota3) / 3) // esta es la formula de nuestro promedio
MessageBox.Show(“El resultado es “+Promedio) // mostramos el resultado en pantalla
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
