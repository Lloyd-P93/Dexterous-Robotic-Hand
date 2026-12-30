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
    public partial class Servomotor_forth_page : Form
    {
        public Servomotor_forth_page()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            serialPort1.Open();
            serialPort1.Write("c");
            serialPort1.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Servocontrol_third_page thirdpage = new Servocontrol_third_page();

            this.Hide();
            thirdpage.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Mainpage Mainpage = new Mainpage();

            this.Hide();
            Mainpage.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Servomotor_fifth_page fifthpage = new Servomotor_fifth_page();
            this.Hide();
            fifthpage.ShowDialog();
        }
    }
}
