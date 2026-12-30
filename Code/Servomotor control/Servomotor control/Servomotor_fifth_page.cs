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
    public partial class Servomotor_fifth_page : Form
    {
        public Servomotor_fifth_page()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Servomotor_forth_page forthpage = new Servomotor_forth_page();

            this.Hide();
            forthpage.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Mainpage Mainpage = new Mainpage();

            this.Hide();
            Mainpage.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            serialPort1.Open();
            serialPort1.Write("d");
            serialPort1.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Servocontrol_sixth_oage sixthpage = new Servocontrol_sixth_oage();
            this.Hide();
            sixthpage.ShowDialog();
        }
    }
}
