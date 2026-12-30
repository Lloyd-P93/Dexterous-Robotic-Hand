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
    public partial class Servocontrol_third_page : Form
    {
        public Servocontrol_third_page()
        {
            InitializeComponent();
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
            serialPort1.Write("b");
            serialPort1.Close();
        }

        private void Servocontrol_third_page_Load(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Servomotor_second_page secondpage = new Servomotor_second_page();
            this.Hide();
            secondpage.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Servomotor_forth_page forthpage = new Servomotor_forth_page();

            this.Hide();
            forthpage.ShowDialog();
        }
    }
}
