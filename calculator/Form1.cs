using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculator
{
    public partial class Form1 : Form
    { float num1, num2;
        int count;
        bool operations = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void bnt0(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "0";
        }

        private void btndbl(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + ",";
        }

        private void btn1(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "1";
        }

        private void btn2(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "2";
        }

        private void btn3(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "3";
        }

        private void btnDelenie(object sender, EventArgs e)
        {
            num1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 4;
            label1.Text = num1.ToString() + "/";
            operations = true;

        }

        private void btn4(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "4";
        }

        private void btn5(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "5";
        }

        private void btn6(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "6";
        }

        private void btn7(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "7";
        }

        private void btn8(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "8";
        }

        private void btn9(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "9";
        }

        private void btnUmnzh(object sender, EventArgs e)
        {
            num1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 3;
            label1.Text = num1.ToString() + "*";
            operations = true;
        }

        private void btnMinus(object sender, EventArgs e)
        {
            num1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 2;
            label1.Text = num1.ToString() + "-";
        }

        private void btnPlus(object sender, EventArgs e)
        {
            num1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 1;
            label1.Text = num1.ToString() + "+";
        }

        private void btnC(object sender, EventArgs e)
        {
            textBox1.Text = "";
            label1.Text = "";
        }

        private void btnStrelka(object sender, EventArgs e)
        {
            int length = textBox1.Text.Length - 1;
            string text = textBox1.Text;
            textBox1.Clear();
            for (int i = 0; i < length; i++)
            {
                textBox1.Text = textBox1.Text + text[i];
            }
        }

        private void btnOtric(object sender, EventArgs e)
        {
            if (operations == true)
            {
                textBox1.Text = "-" + textBox1.Text;
                operations = false;

            }
            else
            {
                textBox1.Text = textBox1.Text.Replace("-", "");
            }
        }

        private void Equalbtn(object sender, EventArgs e)
        {
            Calculate();
            label1.Text = "";
        }
        private void Calculate()
        {
            switch (count)
            {
                case 1: 
                    num2=num1+float.Parse(textBox1.Text);   
                    textBox1.Text = num2.ToString(); break;
                case 2:
                    num2 = num1 - float.Parse(textBox1.Text);
                    textBox1.Text = num2.ToString(); break;
                case 3:
                    num2 = num1 * float.Parse(textBox1.Text);
                    textBox1.Text = num2.ToString(); break;
                case 4:
                    num2 = num1 / float.Parse(textBox1.Text);
                    textBox1.Text = num2.ToString(); break;
                default: break;
            }
        }
        
    }
}
