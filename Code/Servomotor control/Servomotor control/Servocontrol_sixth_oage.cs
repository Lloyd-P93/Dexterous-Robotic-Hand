using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Servomotor_control
{
    public partial class Servocontrol_sixth_oage : Form
    {
        public Servocontrol_sixth_oage()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Mainpage Mainpage = new Mainpage();

            this.Hide();
            Mainpage.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Servomotor_fifth_page fifthpage = new Servomotor_fifth_page();
            this.Hide();
            fifthpage.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            serialPort1.Open();
            serialPort1.Write("e");
            serialPort1.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("TO BE CONTINUOUS ", "Surprise!");
        }
    }
}
//}
