using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        byte price = 0;

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                textBox1.Text = radioButton1.Text;
                price += 20;
                label7.Text = "$" + price.ToString();
            }
            else 
            {
                price -= 20;
                label7.Text = "$" + price.ToString();
            }
       
        }
   
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                textBox1.Text = radioButton2.Text;
                price += 30;
                label7.Text = "$" + price.ToString();
            }
            else
            {
                price -= 30;
                label7.Text = "$" + price.ToString();
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                textBox1.Text = radioButton3.Text;
                price += 40;
                label7.Text = "$" + price.ToString();
            }
            else
            {
                price -= 40;
                label7.Text = "$" + price.ToString();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked)
            {
                price += 5;
                label7.Text = "$" + price.ToString();

                if (textBox2.Text != "")
                  textBox2.Text = checkBox1.Text + "," + textBox2.Text;
                else
                  textBox2.Text = checkBox1.Text;
            }
            else
            {
                price -= 5;
                label7.Text = "$" + price.ToString();

                string[] top =  textBox2.Text.Split(',');

                textBox2.Clear();

                foreach (string s in top) 
                {
                    if (s != checkBox1.Text)
                    {
                        if (textBox2.Text != "")
                            textBox2.Text = s + "," + textBox2.Text;
                        else
                            textBox2.Text = s;
                    }
                }
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox2.Checked)
            {
                price += 5;
                label7.Text = "$" + price.ToString();

                if (textBox2.Text != "")
                    textBox2.Text = checkBox2.Text + "," + textBox2.Text;
                else
                    textBox2.Text = checkBox2.Text;
            }
            else
            {
                price -= 5;
                label7.Text = "$" + price.ToString();

                string[] top = textBox2.Text.Split(',');

                textBox2.Clear();

                foreach (string s in top)
                {
                    if (s != checkBox2.Text)
                    {
                        if (textBox2.Text != "")
                            textBox2.Text = s + "," + textBox2.Text;
                        else
                            textBox2.Text = s;
                    }
                }
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox3.Checked)
            {
                price += 5;
                label7.Text = "$" + price.ToString();
                if (textBox2.Text != "")
                    textBox2.Text = checkBox3.Text + "," + textBox2.Text;
                else
                    textBox2.Text = checkBox3.Text;
            }
            else
            {
                price -= 5;
                label7.Text = price.ToString();

                string[] top = textBox2.Text.Split(',');

                textBox2.Clear();

                foreach (string s in top)
                {
                    if (s != checkBox3.Text)
                    {
                        if (textBox2.Text != "")
                            textBox2.Text = s + "," + textBox2.Text;
                        else
                            textBox2.Text = s;
                    }
                }
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox4.Checked)
            {
                price += 5;
                label7.Text = "$" + price.ToString();

                if (textBox2.Text != "")
                    textBox2.Text = checkBox4.Text + "," + textBox2.Text;
                else
                    textBox2.Text = checkBox4.Text;
            }
            else
            {
                price -= 5;
                label7.Text = "$" + price.ToString();

                string[] top = textBox2.Text.Split(',');

                textBox2.Clear();

                foreach (string s in top)
                {
                    if (s != checkBox4.Text)
                    {
                        if (textBox2.Text != "")
                            textBox2.Text = s + "," + textBox2.Text;
                        else
                            textBox2.Text = s;
                    }
                }
            }
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox5.Checked)
            {
                price += 5;
                label7.Text = "$" + price.ToString();

                if (textBox2.Text != "")
                    textBox2.Text = checkBox5.Text + "," + textBox2.Text;
                else
                    textBox2.Text = checkBox5.Text;
            }
            else
            {
                price -= 5;
                label7.Text = "$" + price.ToString();

                string[] top = textBox2.Text.Split(',');

                textBox2.Clear();

                foreach (string s in top)
                {
                    if (s != checkBox5.Text)
                    {
                        if (textBox2.Text != "")
                            textBox2.Text = s + "," + textBox2.Text;
                        else
                            textBox2.Text = s;
                    }
                }
            }
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox6.Checked)
            {
                price += 5;
                label7.Text = "$" + price.ToString();

                if (textBox2.Text != "")
                    textBox2.Text = checkBox6.Text + "," + textBox2.Text;
                else
                    textBox2.Text = checkBox6.Text;
            }
            else
            {
                price -= 5;
                label7.Text = "$" + price.ToString();

                string[] top = textBox2.Text.Split(',');

                textBox2.Clear();

                foreach (string s in top)
                {
                    if (s != checkBox6.Text)
                    {
                        if (textBox2.Text != "")
                            textBox2.Text = s + "," + textBox2.Text;
                        else
                            textBox2.Text = s;
                    }
                }
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
            {
                textBox3.Text = radioButton4.Text;
            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5.Checked)
            {
                textBox3.Text = radioButton5.Text;
                price += 15;
                label7.Text = "$" + price.ToString();
            }
            else
            { 
                price -= 15;
                label7.Text = "$" + price.ToString();
            }

        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton6.Checked)
            {
                textBox4.Text = radioButton6.Text;
            }
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton7.Checked)
            {
                textBox4.Text = radioButton7.Text;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            radioButton6.Checked = false;
            radioButton7.Checked = false;

            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();

            price = 0;
            label7.Text = "$" + price.ToString();

            button1.Enabled = true;

            groupBox1.Enabled = true;
            groupBox2.Enabled = true;
            groupBox3.Enabled = true;
            groupBox4.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Order Placed Seccessfully !", "Done !",MessageBoxButtons.OK,MessageBoxIcon.Information); 
            groupBox1.Enabled = false;
            groupBox2.Enabled = false;
            groupBox3.Enabled = false;
            groupBox4.Enabled = false;

            button1.Enabled = false;
        }
    }
}
