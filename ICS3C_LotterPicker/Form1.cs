using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ICS3C_LotterPicker
{
    public partial class Form1 : Form
    {
        //start by declaring a random object
        
        // create a global int for max and initialize to 50 (one higher than 49)
        
        // create a global int for min and initialize to 1

        //create six  random integers(num1,num2 etc) no initial value
        

        public Form1()
        {
            InitializeComponent();
        }

        private void generateButton_Click(object sender, EventArgs e)
        {
            //num1:  make num1 a random number between min and max

            //num2:  make num2 a random number between min and max

            // while loop to ensure num1 not equal to num2
            // while (num1==num2)
            //{num2 = next new random number)}

            //num3: make num3 a random number beteen min and max
            // add a while loop to ensure num3 not equal to num2 or num1
            //similar to above but add a second condition with &&


            //num4, 5,6 continue with same pattern mentioned above until 
            // all six numbers are generated


            //output statement lotteryOutputLabel.Text = ... 
            // add all of num1 to num6 in the label side by side similar to 
            // example in assignment


        }
    }
}
