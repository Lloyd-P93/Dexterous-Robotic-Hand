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
    public partial class Servomotor_second_page : Form
    {
        public Servomotor_second_page()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            serialPort1.Open();
            serialPort1.Write("a");
            serialPort1.Close();

        }

        private void Servomotor_second_page_Load(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Mainpage Mainpage = new Mainpage();

            this.Hide();
            Mainpage.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Mainpage Mainpage = new Mainpage();

            this.Hide();
            Mainpage.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Servocontrol_third_page ThirdPage = new Servocontrol_third_page();

            this.Hide();
            ThirdPage.ShowDialog();
            
        }
    }
}
