using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Backprop;

namespace bpnn_activity
{
    public partial class Form1 : Form
    {
        NeuralNet nn;
        int ctr = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            nn = new NeuralNet(4, 1, 1);
        }
        private void btn_train_Click(object sender, EventArgs e)
        {
            for(int j = 0; j < 100; j++)
            {
                ctr++;
                label3.Text = "Training Epochs: " + ctr.ToString();
                (int a, int b, int c, int d, int f)[] training =
                 {
                    (0,0,0,0,0), (0,0,0,1,0), (0,0,1,0,0), (0,0,1,1,0),
                    (0,1,0,0,0), (0,1,0,1,0), (0,1,1,0,0), (0,1,1,1,0),
                    (1,0,0,0,0), (1,0,0,1,0), (1,0,1,0,0), (1,0,1,1,0),
                    (1,1,0,0,0), (1,1,0,1,0), (1,1,1,0,0), (1,1,1,1,1)
                };

                for (int i = 0; i < 100; i++)
                {
                    foreach (var item in training)
                    {
                        nn.setInputs(0, item.a);
                        nn.setInputs(1, item.b);
                        nn.setInputs(2, item.c);
                        nn.setInputs(3, item.d);

                        nn.setDesiredOutput(0, item.f);
                        nn.learn();
                    }
                }
            }
            
        }

        private void btn_test_Click(object sender, EventArgs e)
        {
            nn.setInputs(0, Convert.ToDouble(textBox1.Text));
            nn.setInputs(1, Convert.ToDouble(textBox2.Text));
            nn.setInputs(2, Convert.ToDouble(textBox3.Text));
            nn.setInputs(3, Convert.ToDouble(textBox4.Text));

            nn.run();

            textBox5.Text = "" + Math.Round(nn.getOuputData(0), 4);
        }
    }
}
