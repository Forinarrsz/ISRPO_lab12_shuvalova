using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Svetofor
{
    public partial class Form1 : Form
    {
        private int step = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonstart_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            step++;
            if (step == 1)
            {
                panelRed.BackColor = Color.Red;
                panelYlw.BackColor = Color.Gray;
                panelgreen.BackColor = Color.Gray;
            }

            else if (step == 2)
            {
                panelYlw.BackColor = Color.Yellow;
                panelRed.BackColor = Color.Gray;
                panelgreen.BackColor = Color.Gray;
            }
            else if (step == 3)
            {
                panelgreen.BackColor = Color.Green;
                panelRed.BackColor = Color.Gray;
                panelYlw.BackColor = Color.Gray;
            }

        }
    }
}
