using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Balistica
{
    public partial class Form1 : Form
    {
        private double contador = 0;
        private int x = 0;
        private int y = 0;
        private int X, Y;
        int auxX = 0;
        int auxY = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            X = Convert.ToInt16(textBox1.Text);
            Y = Convert.ToInt16(textBox2.Text);

            x = pictureBox2.Location.X;
            y = pictureBox2.Location.Y;

            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            contador++;

            if((auxX < X) && (auxY < Y))
            {
                pictureBox2.Location = new Point(x, y);
            }
            auxX++;
            auxY++;


            if (Y < 0) // "bateu no chão"
            {
                timer1.Stop();
                return;
            }
        }
    }
}
