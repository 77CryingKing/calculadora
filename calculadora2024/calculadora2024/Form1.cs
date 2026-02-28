using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora2024
{
    public partial class Form1 : Form
    {
        private double Num1, Num2, Result;
        private int op;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label111.Text = "gato";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label111.Text = textBox1.Text;
        }

        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            label1.Text = textBox1.Text;
        }

        private void verToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void activarPanel1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            panel2.Visible = false;
            Form1.ActiveForm.Size = new System.Drawing.Size(430, 370);
            activarPanel1ToolStripMenuItem.Checked = true;
            activarPanel2ToolStripMenuItem.Checked = false;
            cientificaToolStripMenuItem.Checked = false;
        }

        private void activarPanel2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
            panel1.Visible = false;
            Size = new Size(630, 370);
            activarPanel1ToolStripMenuItem.Checked = false;
            activarPanel2ToolStripMenuItem.Checked = true;
            cientificaToolStripMenuItem.Checked = false;
        }

        private void button21_Click(object sender, EventArgs e)
        {

        }

        private void button19_Click(object sender, EventArgs e)
        {

        }

        private void cientificaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            activarPanel1ToolStripMenuItem.Checked = false;
            activarPanel2ToolStripMenuItem.Checked = false;
            cientificaToolStripMenuItem.Checked = true;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text + '5';
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text + '9';
        }

        private void button12_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text + '8';
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Num1 = Convert.ToDouble(textBox2.Text);
            textBox2.Text = "";
            op = 2;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text + '1';
        }

        private void button16_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text + '2';
        }

        private void button17_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text + '3';
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text + '4';
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text + '6';
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text + '7';
        }

        private void button18_Click(object sender, EventArgs e)
        {
            Num1 = Convert.ToDouble(textBox2.Text);
            textBox2.Text = "";
            op = 1;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Num1 = Convert.ToDouble(textBox2.Text);
            textBox2.Text = "";
            op = 3;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Num1 = Convert.ToDouble(textBox2.Text);
            textBox2.Text = "";
            op = 4;
        }

        private void button22_Click(object sender, EventArgs e)
        {
            Num2 = Convert.ToDouble(textBox2.Text);
            switch (op)
            {
                case 1:
                    Result = Num1 + Num2;
                    break;
                case 2:
                    Result = Num1 - Num2;
                    break;
                case 3:
                    Result = Num1 * Num2;
                    break;
                case 4:
                    Result = Num1 / Num2;
                    break;
            }

            textBox2.Text = Result.ToString();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox2.Text.Length > 0)
            {
                textBox2.Text = textBox2.Text.Substring(0, textBox2.Text.Length - 1);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text + '0';
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) &&e.KeyChar!='.' && e.KeyChar!='-')
            {
                e.Handled = true;
            }

            if(e.KeyChar=='.' && ((sender as TextBox).Text.Contains(".")))
            {
                e.Handled = true;
            }
            if(e.KeyChar=='-'&&(sender as TextBox).SelectionStart != 0)
            {
                e.Handled = true;
            }
        }

        private void button21_Click_1(object sender, EventArgs e)
        {
            textBox2.Text = textBox2.Text + '.';
        }
    }
}
