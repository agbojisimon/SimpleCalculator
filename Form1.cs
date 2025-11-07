using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        Double resultValue = 0;
        String OperationPerformed = "";
        bool IsOperationPerformed = false;
        public Form1()
        {
            InitializeComponent();
        }
        private void Button14_Click(object sender, EventArgs e)
        {
            if ((textBoxResult.Text == "0") || (IsOperationPerformed))
                   textBoxResult.Clear();

            IsOperationPerformed = false;
            Button button = (Button)sender;
            if (button.Text == ".")
            {
                if (!textBoxResult.Text.Contains("."))
                textBoxResult.Text = textBoxResult.Text + button.Text;
            }
            else

                textBoxResult.Text = textBoxResult.Text + button.Text;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void OperatorClick(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (resultValue != 0)
            {
                button15.PerformClick();
                OperationPerformed = button.Text;
                resultValue = Double.Parse(textBoxResult.Text);
                CurrentOperation.Text = resultValue + " " + OperationPerformed;
                IsOperationPerformed = true;
            } else
            {
                OperationPerformed = button.Text;
                resultValue = Double.Parse(textBoxResult.Text);
                CurrentOperation.Text = resultValue + " " + OperationPerformed;
                IsOperationPerformed = true;
            }
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            textBoxResult.Text = "0";
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            textBoxResult.Text = "0";
            resultValue = 0;
        }

        private void Button15_Click(object sender, EventArgs e)
        {
            switch (OperationPerformed)
            {
                case "+": 
                    textBoxResult.Text = (resultValue + Double.Parse(textBoxResult.Text)).ToString();
                    break;
                case "-":
                    textBoxResult.Text = (resultValue - Double.Parse(textBoxResult.Text)).ToString();
                    break;
                case "*":
                    textBoxResult.Text = (resultValue * Double.Parse(textBoxResult.Text)).ToString();
                    break;
                case "/":
                    textBoxResult.Text = (resultValue / Double.Parse(textBoxResult.Text)).ToString();
                    break;
                default:
                    break;
            }
            resultValue = Double.Parse(textBoxResult.Text);
            CurrentOperation.Text = " ";
        }
    }
}
