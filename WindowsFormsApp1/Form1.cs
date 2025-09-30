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

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {

        public double x, y, z, E, J, U, R;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //double x = Convert.ToDouble(textBox1.Text);
            //double E = Convert.ToDouble(textBox2.Text);
            //double z = Convert.ToDouble(textBox2.Text);
            //double y = Convert.ToDouble(textBox2.Text);
            double U = Convert.ToDouble(textBox1.Text);
            double R = Convert.ToDouble(textBox2.Text);

            //double y = 1 + x + (Math.Pow(x, 2) / 2);


            //double y = (Math.Pow(x, 2) + Math.Pow(z, 2) / 1 - (Math.Pow(x, 2) - Math.Pow(z, 2) / 2));

            //double y = Math.Sqrt(1 + Math.Sqrt(Math.Abs(x)));

            //double y = Math.Sin(Math.Pow(x, 3)) + (Math.Cos(Math.Pow(x, 4))) - Math.Pow(E, Math.Sqrt(x));

            double J = U / R;


            //label1.Text = y.ToString();
            label1.Text = J.ToString();
            
        }
    }
}
