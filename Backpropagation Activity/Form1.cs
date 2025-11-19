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
namespace Backpropagation_Activity {
    public partial class Form1 : Form {
        
        NeuralNet nn;
        int epochs_performed = 0;
        public Form1() {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) {
            int value;
            if(hNeuronsInput.Text == "" || !int.TryParse(hNeuronsInput.Text, out value)) {
                MessageBox.Show("Please enter valid number of hidden neurons.");
                return;
            }
            int hiddenNeuronsNum = Convert.ToInt16(hNeuronsInput.Text);
            nn = new NeuralNet(4,hiddenNeuronsNum,1);
            epochs_performed = 0;
            label1.Text = "Epochs performed: 0";
        }

        private void button2_Click(object sender, EventArgs e) {
            if(nn == null) {
                MessageBox.Show("Please initialize the neural network first.");
                return;
            }
            bool allOutputsAcceptable = false;


            while(!allOutputsAcceptable){
                nn.setInputs(0, 0f);
                nn.setInputs(1, 0f);
                nn.setInputs(2, 0f);
                nn.setInputs(3, 0f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 1f);
                nn.setInputs(1, 0f);
                nn.setInputs(2, 0f);
                nn.setInputs(3, 0f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 0f);
                nn.setInputs(1, 1f);
                nn.setInputs(2, 0f);
                nn.setInputs(3, 0f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 1f);
                nn.setInputs(1, 1f);
                nn.setInputs(2, 0f);
                nn.setInputs(3, 0f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 0f);
                nn.setInputs(1, 0f);
                nn.setInputs(2, 1f);
                nn.setInputs(3, 0f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 1f);
                nn.setInputs(1, 0f);
                nn.setInputs(2, 1f);
                nn.setInputs(3, 0f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 0f);
                nn.setInputs(1, 1f);
                nn.setInputs(2, 1f);
                nn.setInputs(3, 0f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 1f);
                nn.setInputs(1, 1f);
                nn.setInputs(2, 1f);
                nn.setInputs(3, 0f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 0f);
                nn.setInputs(1, 0f);
                nn.setInputs(2, 0f);
                nn.setInputs(3, 1f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 1f);
                nn.setInputs(1, 0f);
                nn.setInputs(2, 0f);
                nn.setInputs(3, 1f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 0f);
                nn.setInputs(1, 1f);
                nn.setInputs(2, 0f);
                nn.setInputs(3, 1f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 1f);
                nn.setInputs(1, 1f);
                nn.setInputs(2, 0f);
                nn.setInputs(3, 1f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 0f);
                nn.setInputs(1, 0f);
                nn.setInputs(2, 1f);
                nn.setInputs(3, 1f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 1f);
                nn.setInputs(1, 0f);
                nn.setInputs(2, 1f);
                nn.setInputs(3, 1f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 0f);
                nn.setInputs(1, 1f);
                nn.setInputs(2, 1f);
                nn.setInputs(3, 1f);
                nn.setDesiredOutput(0, 0f);
                nn.learn();

                nn.setInputs(0, 1f);
                nn.setInputs(1, 1f);
                nn.setInputs(2, 1f);
                nn.setInputs(3, 1f);
                nn.setDesiredOutput(0, 1f);
                nn.learn();



                epochs_performed++;

                for(int i0 = 0; i0 <= 1;i0++) {
                    for(int i1 = 0; i1 <= 1;i1++) {
                        for(int i2 = 0; i2 <= 1;i2++) {
                            for(int i3 = 0; i3 <= 1;i3++) {
                                nn.setInputs(0, i0);
                                nn.setInputs(1, i1);
                                nn.setInputs(2, i2);
                                nn.setInputs(3, i3);

                                nn.run();

                                double expected = (i0 == 1 && i1 == 1 && i2 == 1 && i3 == 1) ? 1.0 : 0.0;

                                if(Math.Abs(nn.getOuputData(0) - expected) > 0.1) {
                                    allOutputsAcceptable = false;
                                } else {
                                    allOutputsAcceptable = true;
                                }

                            }
                        }
                    }
                }
            }

            label1.Text = "Epochs performed: " + epochs_performed.ToString();
        }

        private void input1_TextChanged(object sender, EventArgs e) {

        }

        private void button3_Click(object sender, EventArgs e) {
            if(nn == null) {
                MessageBox.Show("Please initialize the neural network first.");
                return;
            }
            int value;
            if (
                    input1.Text == "" || !int.TryParse(input1.Text, out value)
                ||  input2.Text == "" || !int.TryParse(input2.Text, out value)
                ||  input3.Text == "" || !int.TryParse(input3.Text, out value)
                ||  input4.Text == "" || !int.TryParse(input4.Text, out value)
                ) {
                MessageBox.Show("Please input valid integer in the textboxes.");
                return;
            }

            nn.setInputs(0, double.Parse(input1.Text));
            nn.setInputs(1, double.Parse(input2.Text));
            nn.setInputs(2, double.Parse(input3.Text));
            nn.setInputs(3, double.Parse(input4.Text));

            nn.run();
            output.Text = nn.getOuputData(0).ToString("F4");
        }

        private void Form1_Load(object sender, EventArgs e) {

        }

        private void hNeuronsInput_TextChanged(object sender, EventArgs e) {
            button1_Click(sender, e);
        }
    }
}
