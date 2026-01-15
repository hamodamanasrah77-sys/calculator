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
    public partial class form1 : Form
    {
        public form1()
        {
            InitializeComponent();
        }

        private void form1_Load(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "0";
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            label1.Text=textBox1.Text;
            label2.Text = "+";
            textBox1.Text = "";
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
            label2.Text = "-";
            textBox1.Text = "";
        }

        private void btnModulo_Click(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
            label2.Text = "%";
            textBox1.Text = "";
        }

        private void btnmultiplication_Click(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
            label2.Text = "*";
            textBox1.Text = "";
        }

        private void btnExponenation_Click(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
            label2.Text = "^";
            textBox1.Text = "";
        }

        private void btnAbsolute_Click(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
            label2.Text = "|x|";
            textBox1.Text = "";
        }

        private void btnRoot_Click(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
            label2.Text = "√";
            textBox1.Text = "";
        }

        private void btnDivison_Click(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
            label2.Text = "÷";
            textBox1.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            label1.Text = "";
            label2.Text = "";
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            double num1 = 0;
            double num2 = 0;
            double result = 0;

            if (label1.Text != "")
                num1 = Convert.ToDouble(label1.Text);

            if (textBox1.Text != "")
                num2 = Convert.ToDouble(textBox1.Text);

            switch (label2.Text)
            {
                case "+":
                    result = num1 + num2;
                    break;

                case "-":
                    result = num1 - num2;
                    break;

                case "*":
                    result = num1 * num2;
                    break;

                case "÷":
                    if (num2 == 0)
                    {
                        textBox1.Text = "Error";
                        return;
                    }
                    result = num1 / num2;
                    break;

                case "%":
                    result = num1 % num2;
                    break;

                case "^":
                    result = Math.Pow(num1, num2);
                    break;

                case "√":
                    result = Math.Sqrt(num1);
                    break;

                case "|x|":
                    result = Math.Abs(num1);
                    break;
            } // ✅ switch CLOSED HERE

            textBox1.Text = result.ToString(); // ✅ NOW IT RUNS
        }


    }
}

